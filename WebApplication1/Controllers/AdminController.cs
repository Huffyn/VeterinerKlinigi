using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Hizmet=await db.Hizmetler.CountAsync();ViewBag.Veteriner=await db.Veterinerler.CountAsync();ViewBag.Hayvan=await db.EvcilHayvanlar.CountAsync();ViewBag.Bekleyen=await db.Randevular.CountAsync(r=>r.Durum==RandevuDurumu.Bekliyor);
        return View(await db.Randevular.Include(r=>r.Hizmet).Include(r=>r.EvcilHayvan).Include(r=>r.Veteriner).OrderByDescending(r=>r.Baslangic).Take(10).ToListAsync());
    }
    public async Task<IActionResult> Rapor()
    {
        var rows=await db.Randevular.Include(r=>r.Hizmet).ToListAsync();
        return View(rows.GroupBy(r=>r.Hizmet!.Ad).Select(g=>new RaporSatiri(g.Key,g.Count(),g.Count(r=>r.Durum==RandevuDurumu.Tamamlandi),g.Where(r=>r.Durum==RandevuDurumu.Tamamlandi).Sum(r=>r.Ucret))).ToList());
    }
}
public record RaporSatiri(string Hizmet,int Toplam,int Tamamlanan,decimal Ciro);
