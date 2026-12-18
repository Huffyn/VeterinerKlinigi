using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
namespace WebApplication1.Controllers;
[Authorize(Roles="Uye,Admin,Veteriner")]
public class HayvanController(ApplicationDbContext db,KlinikService service):Controller
{
    public async Task<IActionResult> Index()=>View(await service.Hayvanlar(User).Include(x=>x.Sahip).OrderBy(x=>x.Ad).ToListAsync());
    async Task Choices()=>ViewBag.Sahipler=new SelectList(await db.Users.Where(u=>db.UserRoles.Any(ur=>ur.UserId==u.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="Uye"))).ToListAsync(),"Id","Email");
    [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Create(){await Choices();return View("Form",new EvcilHayvan());}
    async Task Validate(EvcilHayvan x)
    {
        ModelState.Remove("SahipId");
        if(!User.IsInRole("Admin")) x.SahipId=KlinikService.KullaniciId(User)!;
        if(!await db.Users.AnyAsync(u=>u.Id==x.SahipId&&db.UserRoles.Any(ur=>ur.UserId==u.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="Uye")))) ModelState.AddModelError("SahipId","Geçerli üye seçiniz.");
        if(x.DogumTarihi.Date>DateTime.Today || x.DogumTarihi.Year<1900) ModelState.AddModelError("DogumTarihi","Geçerli doğum tarihi giriniz.");
    }
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo,SahipId")] EvcilHayvan x)
    {await Validate(x);if(!ModelState.IsValid){await Choices();return View("Form",x);}db.Add(x);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Edit(int id)
    {var x=await service.Hayvanlar(User).FirstOrDefaultAsync(h=>h.Id==id);if(x==null)return NotFound();await Choices();return View("Form",x);}
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Edit(int id,[Bind("Ad,Tur,Irk,DogumTarihi,Kilo,SahipId")] EvcilHayvan x)
    {
        x.Id=id;var h=await service.Hayvanlar(User).FirstOrDefaultAsync(h=>h.Id==id);if(h==null)return NotFound();
        x.SahipId=h.SahipId;await Validate(x);if(!ModelState.IsValid){await Choices();return View("Form",x);}
        h.Ad=x.Ad;h.Tur=x.Tur;h.Irk=x.Irk;h.DogumTarihi=x.DogumTarihi;h.Kilo=x.Kilo;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    [HttpPost,Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Delete(int id)
    {
        var h=await service.Hayvanlar(User).FirstOrDefaultAsync(h=>h.Id==id);if(h==null)return NotFound();
        if(await db.Randevular.AnyAsync(r=>r.EvcilHayvanId==id)||await db.AsiKayitlari.AnyAsync(a=>a.EvcilHayvanId==id))TempData["Error"]="Randevu veya aşı geçmişi bulunan hayvan silinemez.";
        else{db.Remove(h);await db.SaveChangesAsync();}
        return RedirectToAction(nameof(Index));
    }
}
