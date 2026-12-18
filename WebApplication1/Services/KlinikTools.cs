using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using WebApplication1.Models;

namespace WebApplication1.Services;

[McpServerToolType]
public class KlinikTools(KlinikService service)
{
    [McpServerTool(Name="uygun_saatler"),Description("Belirtilen hizmet ve tarihte uygun veteriner ve boş saatleri listeler (yyyy-MM-dd).")]
    public async Task<string> UygunSaatler(ClaimsPrincipal user,int hizmetId,string tarih)
    {
        if(!user.IsInRole("Uye")) return "Yetkiniz yok.";
        if(!DateTime.TryParseExact(tarih,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var date)) return "Tarih biçimi yyyy-MM-dd olmalıdır.";
        return JsonSerializer.Serialize(await service.UygunSaatler(hizmetId,date));
    }
    [McpServerTool(Name="asi_takvimi"),Description("Sadece hesabınıza ait, adı verilen hayvanın aşı geçmişini ve sonraki dozlarını listeler.")]
    public async Task<string> AsiTakvimi(ClaimsPrincipal user,string hayvanAdi)
    {
        if(!user.IsInRole("Uye")) return "Yetkiniz yok.";
        var matches=await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(service.Hayvanlar(user).Where(h=>h.Ad==hayvanAdi));
        if(matches.Count!=1) return matches.Count==0?"Hayvan bulunamadı.":"Aynı isimde birden fazla hayvan var; lütfen sitede farklı adlar belirleyin.";
        return JsonSerializer.Serialize(await service.Asilar(user,matches[0].Id));
    }
    [McpServerTool(Name="randevu_olustur"),Description("Kendi hayvanınız için Bekliyor durumunda randevu oluşturur. Tarih saat biçimi yyyy-MM-dd HH:mm, yerel klinik saati.")]
    public async Task<string> RandevuOlustur(ClaimsPrincipal user,int evcilHayvanId,int hizmetId,int veterinerId,string baslangic)
    {
        if(!user.IsInRole("Uye")) return "Yetkiniz yok.";
        if(!DateTime.TryParseExact(baslangic,"yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var date)) return "Tarih biçimi yyyy-MM-dd HH:mm olmalıdır.";
        return JsonSerializer.Serialize(await service.Kaydet(user,new RandevuForm{EvcilHayvanId=evcilHayvanId,HizmetId=hizmetId,VeterinerId=veterinerId,Baslangic=date}));
    }
}
