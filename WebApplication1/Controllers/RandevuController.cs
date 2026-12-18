using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
namespace WebApplication1.Controllers;
[Authorize(Roles="Uye,Admin,Veteriner")]
public class RandevuController(ApplicationDbContext db,KlinikService service):Controller
{
    public async Task<IActionResult> Index()=>View(await service.Randevular(User).OrderByDescending(r=>r.Baslangic).ToListAsync());
    async Task Choices()
    {
        ViewBag.Hayvanlar=new SelectList(await service.Hayvanlar(User).ToListAsync(),"Id","Ad");
        ViewBag.Hizmetler=new SelectList(await db.Hizmetler.OrderBy(h=>h.Ad).ToListAsync(),"Id","Ad");
        ViewBag.Veterinerler=new SelectList(await service.Veterinerler(),"Id","AdSoyad");
    }
    [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Create(){await Choices();return View("Form",new RandevuForm());}
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Create(RandevuForm x){x.Id=0;return await Kaydet(x);}
    [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Edit(int id)
    {
        var r=await service.Randevular(User).FirstOrDefaultAsync(r=>r.Id==id&&r.Durum==RandevuDurumu.Bekliyor);
        if(r==null)return NotFound();await Choices();return View("Form",new RandevuForm{Id=id,EvcilHayvanId=r.EvcilHayvanId,HizmetId=r.HizmetId,VeterinerId=r.VeterinerId,Baslangic=r.Baslangic});
    }
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Edit(int id,RandevuForm x){x.Id=id;return await Kaydet(x);}
    async Task<IActionResult> Kaydet(RandevuForm x)
    {
        if(ModelState.IsValid){var result=await service.Kaydet(User,x);if(result.Basarili){TempData["Success"]=result.Mesaj;return RedirectToAction(nameof(Index));}ModelState.AddModelError("",result.Mesaj);}
        await Choices();return View("Form",x);
    }
    public async Task<IActionResult> Details(int id){var r=await service.Randevular(User).FirstOrDefaultAsync(r=>r.Id==id);return r==null?NotFound():View(r);}
    [HttpPost,Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Durum(int id,RandevuDurumu durum,string? not)
    {var error=await service.DurumDegistir(User,id,durum,not);TempData[error==null?"Success":"Error"]=error??"Randevu güncellendi.";return RedirectToAction(nameof(Details),new{id});}
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Delete(int id)
    {
        var r=await service.Randevular(User).FirstOrDefaultAsync(r=>r.Id==id);if(r==null)return NotFound();
        if(!User.IsInRole("Admin")&&r.Durum!=RandevuDurumu.Bekliyor&&r.Durum!=RandevuDurumu.Reddedildi)TempData["Error"]="Sadece bekleyen veya reddedilen randevular silinebilir.";
        else{db.Remove(r);await db.SaveChangesAsync();}
        return RedirectToAction(nameof(Index));
    }
}
