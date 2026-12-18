using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers;
[Authorize(Roles="Admin")]
public class VeterinerController(ApplicationDbContext db,UserManager<IdentityUser> users):Controller
{
    async Task Choices()=>ViewBag.Hizmetler=new MultiSelectList(await db.Hizmetler.OrderBy(x=>x.Ad).ToListAsync(),"Id","Ad");
    public async Task<IActionResult> Index()=>View(await db.Veterinerler.Include(x=>x.Kullanici).Include(x=>x.Hizmetler).ToListAsync());
    public async Task<IActionResult> Create(){await Choices();return View("Form",new VeterinerForm());}
    [HttpPost] public async Task<IActionResult> Create(VeterinerForm model)
    {
        model.Id=0;
        var hs=await db.Hizmetler.Where(h=>model.HizmetIds.Contains(h.Id)).ToListAsync();
        if(hs.Count==0 || hs.Count!=model.HizmetIds.Distinct().Count()) ModelState.AddModelError("HizmetIds","Geçerli hizmet seçiniz.");
        if(!string.IsNullOrEmpty(model.Email) && await users.FindByEmailAsync(model.Email)!=null) ModelState.AddModelError("Email","Veteriner için yeni ve kullanılmamış e-posta giriniz.");
        if(string.IsNullOrWhiteSpace(model.Password)) ModelState.AddModelError("Password","İlk şifre zorunlu.");
        if(ModelState.IsValid)
        {
            await using var tx=await db.Database.BeginTransactionAsync();
            var u=new IdentityUser{UserName=model.Email,Email=model.Email,EmailConfirmed=true};
            var result=await users.CreateAsync(u,model.Password!);
            if(result.Succeeded) result=await users.AddToRoleAsync(u,"Veteriner");
            if(result.Succeeded)
            {
                db.Veterinerler.Add(new Veteriner{AdSoyad=model.AdSoyad,Uzmanlik=model.Uzmanlik,KullaniciId=u.Id,Hizmetler=hs});
                await db.SaveChangesAsync(); await tx.CommitAsync(); return RedirectToAction(nameof(Index));
            }
            foreach(var e in result.Errors) ModelState.AddModelError("",e.Description);
            await tx.RollbackAsync();
        }
        await Choices();return View("Form",model);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var v=await db.Veterinerler.Include(x=>x.Kullanici).Include(x=>x.Hizmetler).FirstOrDefaultAsync(x=>x.Id==id);
        if(v==null)return NotFound();
        await Choices();return View("Form",new VeterinerForm{Id=id,AdSoyad=v.AdSoyad,Uzmanlik=v.Uzmanlik,Email=v.Kullanici!.Email!,HizmetIds=v.Hizmetler.Select(h=>h.Id).ToArray()});
    }
    [HttpPost] public async Task<IActionResult> Edit(int id,VeterinerForm model)
    {
        model.Id=id;
        var v=await db.Veterinerler.Include(x=>x.Kullanici).Include(x=>x.Hizmetler).FirstOrDefaultAsync(x=>x.Id==id);
        if(v==null)return NotFound();
        model.Email=v.Kullanici!.Email!; ModelState.Remove("Email"); ModelState.Remove("Password");
        var hs=await db.Hizmetler.Where(h=>model.HizmetIds.Contains(h.Id)).ToListAsync();
        if(hs.Count==0 || hs.Count!=model.HizmetIds.Distinct().Count()) ModelState.AddModelError("HizmetIds","Geçerli hizmet seçiniz.");
        if(!ModelState.IsValid){await Choices();return View("Form",model);}
        v.AdSoyad=model.AdSoyad;v.Uzmanlik=model.Uzmanlik;v.Hizmetler=hs;
        await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    [HttpPost] public async Task<IActionResult> Delete(int id)
    {
        var v=await db.Veterinerler.FindAsync(id);if(v==null)return NotFound();
        if(await db.Randevular.AnyAsync(r=>r.VeterinerId==id)){TempData["Error"]="Randevu geçmişi olan hekim silinemez.";return RedirectToAction(nameof(Index));}
        await using var tx=await db.Database.BeginTransactionAsync();
        var u=await users.FindByIdAsync(v.KullaniciId);db.Remove(v);await db.SaveChangesAsync();
        if(u!=null)
        {
            var result=await users.RemoveFromRoleAsync(u,"Veteriner");
            if(!result.Succeeded){await tx.RollbackAsync();TempData["Error"]="Hekim hesabı güncellenemedi.";return RedirectToAction(nameof(Index));}
            await users.UpdateSecurityStampAsync(u);
        }
        await tx.CommitAsync();return RedirectToAction(nameof(Index));
    }
}
