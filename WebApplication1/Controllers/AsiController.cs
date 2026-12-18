using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
namespace WebApplication1.Controllers;
[Authorize(Roles="Uye,Admin,Veteriner")]
public class AsiController(ApplicationDbContext db,KlinikService service):Controller
{
    IQueryable<AsiKaydi> Kayitlar() { var ids=service.Hayvanlar(User).Select(h=>h.Id); return db.AsiKayitlari.Include(a=>a.EvcilHayvan).Where(a=>ids.Contains(a.EvcilHayvanId)); }
    async Task Choices()=>ViewBag.Hayvanlar=new SelectList(await service.Hayvanlar(User).ToListAsync(),"Id","Ad");
    public async Task<IActionResult> Index(int? hayvanId)
    {
        if(hayvanId.HasValue && !await service.Hayvanlar(User).AnyAsync(h=>h.Id==hayvanId))return NotFound();
        if(hayvanId.HasValue) return View(await service.Asilar(User,hayvanId.Value));
        var data=new List<AsiDto>();foreach(var h in await service.Hayvanlar(User).ToListAsync())data.AddRange((await service.Asilar(User,h.Id))!);
        return View(data.OrderBy(a=>a.SonrakiDoz).ToList());
    }
    [Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Create(int? hayvanId){await Choices();return View("Form",new AsiKaydi{EvcilHayvanId=hayvanId??0});}
    async Task Validate(AsiKaydi x)
    {
        if(!await service.Hayvanlar(User).AnyAsync(h=>h.Id==x.EvcilHayvanId)) ModelState.AddModelError("EvcilHayvanId","Hayvan bulunamadı.");
        if(x.YapildigiTarih.Date>DateTime.Today || x.YapildigiTarih.Year<1900)ModelState.AddModelError("YapildigiTarih","Aşı tarihi geçerli olmalıdır.");
        if(x.SonrakiDoz.Date<=x.YapildigiTarih.Date)ModelState.AddModelError("SonrakiDoz","Sonraki doz aşı tarihinden sonra olmalıdır.");
    }
    [HttpPost,Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Create([Bind("EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDoz")] AsiKaydi x)
    {await Validate(x);if(!ModelState.IsValid){await Choices();return View("Form",x);}db.Add(x);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Edit(int id){var x=await Kayitlar().FirstOrDefaultAsync(a=>a.Id==id);if(x==null)return NotFound();await Choices();return View("Form",x);}
    [HttpPost,Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Edit(int id,[Bind("EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDoz")] AsiKaydi x)
    {
        x.Id=id;var a=await Kayitlar().FirstOrDefaultAsync(a=>a.Id==id);if(a==null)return NotFound();await Validate(x);if(!ModelState.IsValid){await Choices();return View("Form",x);}
        a.EvcilHayvanId=x.EvcilHayvanId;a.AsiAdi=x.AsiAdi;a.YapildigiTarih=x.YapildigiTarih;a.SonrakiDoz=x.SonrakiDoz;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    [HttpPost,Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Delete(int id){var a=await Kayitlar().FirstOrDefaultAsync(a=>a.Id==id);if(a==null)return NotFound();db.Remove(a);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
}
