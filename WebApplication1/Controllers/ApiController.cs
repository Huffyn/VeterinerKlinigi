using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Security;
using WebApplication1.Services;
namespace WebApplication1.Controllers;
[ApiController,Route("api")]
public class ApiController(ApplicationDbContext db,KlinikService service):ControllerBase
{
    [HttpGet("veterinerler")] public async Task<IActionResult> Veterinerler([FromQuery]int? hizmetId)=>Ok(await service.Veterinerler(hizmetId));
    [HttpGet("uygun-saatler")] public async Task<IActionResult> UygunSaatler(int hizmetId,DateTime tarih)
    {
        if(tarih.Date<DateTime.Today||tarih.Date>DateTime.Today.AddDays(365))return BadRequest(new{mesaj="Geçerli bir tarih seçiniz."});
        if(!await db.Hizmetler.AnyAsync(h=>h.Id==hizmetId))return NotFound(new{mesaj="Hizmet bulunamadı."});
        return Ok(await service.UygunSaatler(hizmetId,tarih));
    }
    [Authorize(Policy="McpMember"),HttpGet("hayvanlar/{hayvanId:int}/asilar")] public async Task<IActionResult> Asilar(int hayvanId)
    {var data=await service.Asilar(User,hayvanId);return data==null?NotFound():Ok(data);}
    [Authorize(Policy="McpMember"),HttpGet("randevular/{id:int}")] public async Task<IActionResult> Randevu(int id)
    {var r=await service.Randevular(User).FirstOrDefaultAsync(r=>r.Id==id);return r==null?NotFound():Ok(KlinikService.ToDto(r));}
    [Authorize(Policy="McpMember"),IgnoreAntiforgeryToken,HttpPost("randevular")] public async Task<IActionResult> Create([FromBody]RandevuForm model)
    {model.Id=0;var result=await service.Kaydet(User,model);return !result.Basarili?BadRequest(result):CreatedAtAction(nameof(Randevu),new{id=result.Randevu!.Id},result.Randevu);}
}
