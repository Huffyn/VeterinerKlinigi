using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApplication1.Data;
namespace WebApplication1.Security;

public class TokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ApplicationDbContext db, UserManager<IdentityUser> users) : AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
    public const string SchemeName="ClinicToken";
    public static string Hash(string token)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header=Request.Headers.Authorization.ToString();
        if(!header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)) return AuthenticateResult.NoResult();
        var token=header[7..].Trim();
        if(token.Length!=64) return AuthenticateResult.Fail("Invalid token.");
        var record=await db.McpTokenleri.AsNoTracking().FirstOrDefaultAsync(t=>t.Hash==Hash(token)&&t.SonKullanim>DateTime.UtcNow);
        if(record==null) return AuthenticateResult.Fail("Invalid or expired token.");
        var user=await users.FindByIdAsync(record.KullaniciId);
        if(user==null || !await users.IsInRoleAsync(user,"Uye") || await users.IsLockedOutAsync(user)) return AuthenticateResult.Fail("User not authorized.");
        var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,user.Id),new Claim(ClaimTypes.Name,user.UserName??user.Id),new Claim(ClaimTypes.Role,"Uye")},SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity),SchemeName));
    }
}
