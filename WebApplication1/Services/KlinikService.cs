using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class KlinikService(ApplicationDbContext db)
{
    // Randevu kontrolü ve yazımı aynı kilit altında yapılır (tek uygulama/SQLite).
    static readonly SemaphoreSlim YazmaKilidi = new(1,1);
    public static string? KullaniciId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
    public IQueryable<EvcilHayvan> Hayvanlar(ClaimsPrincipal user)
    {
        var id=KullaniciId(user);
        if(user.IsInRole("Admin")) return db.EvcilHayvanlar;
        if(user.IsInRole("Veteriner")) return db.EvcilHayvanlar.Where(h=>db.Randevular.Any(r=>r.EvcilHayvanId==h.Id && r.Veteriner!.KullaniciId==id && r.Durum!=RandevuDurumu.Reddedildi));
        return db.EvcilHayvanlar.Where(h=>h.SahipId==id);
    }
    public IQueryable<Randevu> Randevular(ClaimsPrincipal user)
    {
        var id=KullaniciId(user);
        var q=db.Randevular.Include(r=>r.EvcilHayvan).Include(r=>r.Veteriner).Include(r=>r.Hizmet).AsQueryable();
        if(user.IsInRole("Admin")) return q;
        if(user.IsInRole("Veteriner")) return q.Where(r=>r.Veteriner!.KullaniciId==id);
        return q.Where(r=>r.EvcilHayvan!.SahipId==id);
    }
    public async Task<List<VeterinerDto>> Veterinerler(int? hizmetId=null)
    {
        var q=db.Veterinerler.Include(v=>v.Hizmetler).AsQueryable();
        if(hizmetId.HasValue) q=q.Where(v=>v.Hizmetler.Any(h=>h.Id==hizmetId));
        return (await q.OrderBy(v=>v.AdSoyad).ToListAsync()).Select(v=>new VeterinerDto(v.Id,v.AdSoyad,v.Uzmanlik,v.Hizmetler.Select(h=>h.Ad).ToArray())).ToList();
    }
    public async Task<List<AsiDto>?> Asilar(ClaimsPrincipal user,int hayvanId)
    {
        if(!await Hayvanlar(user).AnyAsync(h=>h.Id==hayvanId)) return null;
        var rows=await db.AsiKayitlari.Include(a=>a.EvcilHayvan).Where(a=>a.EvcilHayvanId==hayvanId).OrderBy(a=>a.SonrakiDoz).ToListAsync();
        return rows.Select(a=>new AsiDto(a.Id,a.EvcilHayvan!.Ad,a.AsiAdi,a.YapildigiTarih,a.SonrakiDoz,a.SonrakiDoz.Date<=DateTime.Today.AddDays(30))).ToList();
    }
    static bool Kapsiyor(CalismaSaati saat,DateTime bas,DateTime bit) => bas.Date==bit.Date && TimeOnly.FromDateTime(bas)>=saat.Baslangic && TimeOnly.FromDateTime(bit)<=saat.Bitis;
    public async Task<List<SaatDto>> UygunSaatler(int hizmetId,DateTime tarih)
    {
        tarih=tarih.Date;
        var hizmet=await db.Hizmetler.FindAsync(hizmetId);
        if(hizmet==null || tarih<DateTime.Today || tarih>DateTime.Today.AddDays(365)) return [];
        var vets=await db.Veterinerler.Where(v=>v.Hizmetler.Any(h=>h.Id==hizmetId)).ToListAsync();
        var hours=await db.CalismaSaatleri.Where(x=>x.Gun==tarih.DayOfWeek).ToListAsync();
        var end=tarih.AddDays(1);
        var busy=await db.Randevular.Where(x=>x.Durum!=RandevuDurumu.Reddedildi && x.Baslangic<end && x.Bitis>tarih).ToListAsync();
        var result=new List<SaatDto>();
        foreach(var vet in vets)
            for(var t=tarih; t<end; t=t.AddMinutes(15))
            {
                var bit=t.AddMinutes(hizmet.Sure);
                if(t<=DateTime.Now || !hours.Any(x=>x.VeterinerId==null && Kapsiyor(x,t,bit)) || !hours.Any(x=>x.VeterinerId==vet.Id && Kapsiyor(x,t,bit))) continue;
                if(busy.Any(x=>x.VeterinerId==vet.Id && x.Baslangic<bit && x.Bitis>t)) continue;
                result.Add(new(vet.Id,vet.AdSoyad,t,bit));
            }
        return result;
    }
    public static RandevuDto ToDto(Randevu r)=>new(r.Id,r.EvcilHayvan?.Ad??"",r.Veteriner?.AdSoyad??"",r.Hizmet?.Ad??"",r.Baslangic,r.Bitis,r.Sure,r.Ucret,r.Durum.ToString(),r.MuayeneNotu);

    public async Task<RandevuSonuc> Kaydet(ClaimsPrincipal user,RandevuForm form)
    {
        if(!user.IsInRole("Uye")&&!user.IsInRole("Admin")) return new(false,"Bu işleme yetkiniz yok.");
        await YazmaKilidi.WaitAsync();
        try
        {
            var hayvan=await Hayvanlar(user).FirstOrDefaultAsync(h=>h.Id==form.EvcilHayvanId);
            var hizmet=await db.Hizmetler.FindAsync(form.HizmetId);
            var vet=await db.Veterinerler.Include(v=>v.Hizmetler).FirstOrDefaultAsync(v=>v.Id==form.VeterinerId);
            if(hayvan==null || hizmet==null || vet==null) return new(false,"Hayvan, hizmet veya hekim bulunamadı.");
            if(!vet.Hizmetler.Any(h=>h.Id==hizmet.Id)) return new(false,"Hekim bu hizmeti vermiyor.");
            if(form.Baslangic<=DateTime.Now || form.Baslangic>DateTime.Today.AddDays(365) || form.Baslangic.Minute%15!=0 || form.Baslangic.Second!=0) return new(false,"Gelecekte, 15 dakikalık aralıklara uygun bir saat seçiniz.");
            var bitis=form.Baslangic.AddMinutes(hizmet.Sure);
            var hours=await db.CalismaSaatleri.Where(s=>s.Gun==form.Baslangic.DayOfWeek && (s.VeterinerId==null || s.VeterinerId==vet.Id)).ToListAsync();
            if(!hours.Any(s=>s.VeterinerId==null&&Kapsiyor(s,form.Baslangic,bitis))||!hours.Any(s=>s.VeterinerId==vet.Id&&Kapsiyor(s,form.Baslangic,bitis))) return new(false,"Hizmet süresi klinik veya hekim çalışma saatlerini aşıyor.");
            if(await db.Randevular.AnyAsync(r=>r.Id!=form.Id && r.Durum!=RandevuDurumu.Reddedildi && (r.VeterinerId==vet.Id||r.EvcilHayvanId==hayvan.Id) && r.Baslangic<bitis && r.Bitis>form.Baslangic)) return new(false,"Hekim veya hayvan için çakışan bir randevu bulunuyor.");
            Randevu r;
            if(form.Id==0) { r=new(); db.Randevular.Add(r); }
            else
            {
                var existing=await Randevular(user).FirstOrDefaultAsync(r=>r.Id==form.Id);
                if(existing==null || existing.Durum!=RandevuDurumu.Bekliyor) return new(false,"Yalnızca bekleyen randevular düzenlenebilir.");
                r=existing;
            }
            r.EvcilHayvan=hayvan; r.Veteriner=vet; r.Hizmet=hizmet; r.Baslangic=form.Baslangic; r.Bitis=bitis; r.Sure=hizmet.Sure; r.Ucret=hizmet.Ucret; r.Durum=RandevuDurumu.Bekliyor;
            await db.SaveChangesAsync();
            return new(true,"Randevu oluşturuldu / güncellendi. Onay bekleniyor.",ToDto(r));
        }
        finally { YazmaKilidi.Release(); }
    }
    public async Task<string?> DurumDegistir(ClaimsPrincipal user,int id,RandevuDurumu durum,string? not)
    {
        if(!user.IsInRole("Admin")&&!user.IsInRole("Veteriner")) return "Yetkiniz yok.";
        var r=await Randevular(user).FirstOrDefaultAsync(r=>r.Id==id);
        if(r==null) return "Randevu bulunamadı.";
        if(r.Durum==RandevuDurumu.Bekliyor && (durum==RandevuDurumu.Onaylandi || durum==RandevuDurumu.Reddedildi)) r.Durum=durum;
        else if(r.Durum==RandevuDurumu.Onaylandi && durum==RandevuDurumu.Tamamlandi && r.Bitis<=DateTime.Now && user.IsInRole("Veteriner") && !string.IsNullOrWhiteSpace(not) && not.Length<=2000)
        { r.Durum=durum; r.MuayeneNotu=not; }
        else if(r.Durum==RandevuDurumu.Tamamlandi && durum==RandevuDurumu.Tamamlandi && user.IsInRole("Veteriner") && !string.IsNullOrWhiteSpace(not) && not.Length<=2000) r.MuayeneNotu=not;
        else return "Geçersiz durum geçişi. Muayene notu için randevu bitmiş olmalıdır.";
        await db.SaveChangesAsync(); return null;
    }
}
