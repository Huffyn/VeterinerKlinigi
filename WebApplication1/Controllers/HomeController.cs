using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers;
public class HomeController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()
    {
        if(User.IsInRole("Admin"))return RedirectToAction("Index","Admin");
        if(User.IsInRole("Veteriner"))return RedirectToAction("Index","Randevu");
        ViewBag.Hekimler=await db.Veterinerler.OrderBy(v=>v.AdSoyad).ToListAsync();
        return View(await db.Hizmetler.OrderBy(h=>h.Ad).ToListAsync());
    }
    public IActionResult Privacy()=>View();
    [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)]
    public IActionResult Error()=>View(new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});
}
