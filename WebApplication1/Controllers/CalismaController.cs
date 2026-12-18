using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers;
[Authorize(Roles="Admin")]
public class CalismaController(ApplicationDbContext db):Controller
{
    async Task Choices()=>ViewBag.Veterinerler=new SelectList(await db.Veterinerler.ToListAsync(),"Id","AdSoyad");
    public async Task<IActionResult> Index()=>View(await db.CalismaSaatleri.Include(x=>x.Veteriner).OrderBy(x=>x.VeterinerId).ThenBy(x=>x.Gun).ToListAsync());
    public async Task<IActionResult> Create(){await Choices();return View("Form",new CalismaSaati());}
    async Task Validate(CalismaSaati model)
    {
        if(model.Baslangic>=model.Bitis) ModelState.AddModelError("Bitis","Bitiş başlangıçtan sonra olmalıdır.");
        if(model.VeterinerId.HasValue && !await db.Veterinerler.AnyAsync(v=>v.Id==model.VeterinerId)) ModelState.AddModelError("VeterinerId","Hekim bulunamadı.");
    }
    [HttpPost] public async Task<IActionResult> Create([Bind("VeterinerId,Gun,Baslangic,Bitis")] CalismaSaati model)
    {await Validate(model);if(!ModelState.IsValid){await Choices();return View("Form",model);}db.Add(model);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var x=await db.CalismaSaatleri.FindAsync(id);if(x==null)return NotFound();await Choices();return View("Form",x);}
    [HttpPost] public async Task<IActionResult> Edit(int id,[Bind("VeterinerId,Gun,Baslangic,Bitis")] CalismaSaati model)
    {
        model.Id=id;await Validate(model);if(!ModelState.IsValid){await Choices();return View("Form",model);}
        var x=await db.CalismaSaatleri.FindAsync(id);if(x==null)return NotFound();x.VeterinerId=model.VeterinerId;x.Gun=model.Gun;x.Baslangic=model.Baslangic;x.Bitis=model.Bitis;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    [HttpPost] public async Task<IActionResult> Delete(int id){var x=await db.CalismaSaatleri.FindAsync(id);if(x==null)return NotFound();db.Remove(x);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
}
