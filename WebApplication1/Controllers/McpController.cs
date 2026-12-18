using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Security;
using WebApplication1.Services;
namespace WebApplication1.Controllers;
[Authorize(Roles="Uye")]
public class McpController(ApplicationDbContext db):Controller
{
    public IActionResult Index(){Response.Headers.CacheControl="no-store";return View();}
    [HttpPost] public async Task<IActionResult> Create()
    {
        Response.Headers.CacheControl="no-store";
        var userId=KlinikService.KullaniciId(User)!;
        var old=await db.McpTokenleri.Where(x=>x.KullaniciId==userId).ToListAsync();db.RemoveRange(old);
        var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        db.Add(new McpToken{KullaniciId=userId,Hash=TokenHandler.Hash(token),SonKullanim=DateTime.UtcNow.AddDays(7)});await db.SaveChangesAsync();ViewBag.Token=token;return View("Index");
    }
    [HttpPost] public async Task<IActionResult> Revoke()
    {var id=KlinikService.KullaniciId(User);db.RemoveRange(await db.McpTokenleri.Where(x=>x.KullaniciId==id).ToListAsync());await db.SaveChangesAsync();TempData["Success"]="Erişim anahtarı iptal edildi.";return RedirectToAction(nameof(Index));}
}
