using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers;
[Authorize(Roles="Admin")]
public class HizmetController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()=>View(await db.Hizmetler.OrderBy(h=>h.Ad).ToListAsync());
    public IActionResult Create()=>View("Form",new Hizmet());
    [HttpPost] public async Task<IActionResult> Create([Bind("Ad,Aciklama,Sure,Ucret")] Hizmet model)
    {
        if(!ModelState.IsValid) return View("Form",model);
        db.Add(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var item=await db.Hizmetler.FindAsync(id); return item==null?NotFound():View("Form",item); }
    [HttpPost] public async Task<IActionResult> Edit(int id,[Bind("Ad,Aciklama,Sure,Ucret")] Hizmet model)
    {
        model.Id=id; if(!ModelState.IsValid) return View("Form",model);
        var item=await db.Hizmetler.FindAsync(id); if(item==null) return NotFound();
        item.Ad=model.Ad; item.Aciklama=model.Aciklama; item.Sure=model.Sure; item.Ucret=model.Ucret;
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpPost] public async Task<IActionResult> Delete(int id)
    {
        var item=await db.Hizmetler.FindAsync(id); if(item==null) return NotFound();
        if(await db.Randevular.AnyAsync(x=>x.HizmetId==id)) TempData["Error"]="Randevu geçmişi bulunan hizmet silinemez.";
        else {db.Remove(item); await db.SaveChangesAsync();}
        return RedirectToAction(nameof(Index));
    }
}
