using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<IdentityUser>>();

            var configuration =
                services.GetRequiredService<IConfiguration>();

            var environment =
                services.GetRequiredService<IWebHostEnvironment>();

            // Kullanici rollerini olustur
            string[] roller = { "Admin", "Veteriner", "Uye" };

            foreach (string rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    KontrolEt(await roleManager.CreateAsync(
                        new IdentityRole(rol)));
                }
            }

            // Gelistirme ortaminda admin hesabi olustur
            string adminEmail = "G211210009@sakarya.edu.tr";
            string? adminPassword = configuration["AdminPassword"];

            if (environment.IsDevelopment() &&
                !string.IsNullOrEmpty(adminPassword))
            {
                var admin = await userManager.FindByEmailAsync(adminEmail);

                if (admin == null)
                {
                    admin = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    KontrolEt(await userManager.CreateAsync(
                        admin, adminPassword));

                    KontrolEt(await userManager.AddToRoleAsync(
                        admin, "Admin"));
                }
            }

            var db=services.GetRequiredService<ApplicationDbContext>();
            if (environment.IsDevelopment() && !await db.Hizmetler.AnyAsync())
            {
                db.Hizmetler.AddRange(
                    new Hizmet{Ad="Genel muayene",Aciklama="Rutin sağlık kontrolü",Sure=30,Ucret=800},
                    new Hizmet{Ad="Aşı",Aciklama="Koruyucu sağlık hizmeti",Sure=15,Ucret=650},
                    new Hizmet{Ad="Diş temizliği",Sure=45,Ucret=1500},
                    new Hizmet{Ad="Cerrahi",Sure=90,Ucret=4500});
                await db.SaveChangesAsync();
            }
            if (environment.IsDevelopment() && !await db.CalismaSaatleri.AnyAsync(x=>x.VeterinerId==null))
            {
                for(var day=1;day<=6;day++) db.CalismaSaatleri.Add(new CalismaSaati{Gun=(DayOfWeek)day,Baslangic=new TimeOnly(9,0),Bitis=new TimeOnly(17,0)});
                await db.SaveChangesAsync();
            }
            var vetPassword=configuration["VetPassword"];
            if(environment.IsDevelopment() && !string.IsNullOrEmpty(vetPassword) && !await db.Veterinerler.AnyAsync())
            {
                const string email="veteriner@example.com";
                if(await userManager.FindByEmailAsync(email)==null)
                {
                    var account=new IdentityUser{UserName=email,Email=email,EmailConfirmed=true};
                    KontrolEt(await userManager.CreateAsync(account,vetPassword));
                    KontrolEt(await userManager.AddToRoleAsync(account,"Veteriner"));
                    var vet=new Veteriner{AdSoyad="Dr. Deniz Yılmaz",Uzmanlik="Küçük hayvan, genel muayene",KullaniciId=account.Id,Hizmetler=await db.Hizmetler.ToListAsync()};
                    db.Veterinerler.Add(vet);
                    for(var day=1;day<=6;day++) db.CalismaSaatleri.Add(new CalismaSaati{Veteriner=vet,Gun=(DayOfWeek)day,Baslangic=new TimeOnly(9,0),Bitis=new TimeOnly(17,0)});
                    await db.SaveChangesAsync();
                }
            }

            // Test kullanicisina Uye rolu ver
            var testKullanici =
                await userManager.FindByEmailAsync("uye@example.com");

            if (testKullanici != null &&
                !await userManager.IsInRoleAsync(testKullanici, "Uye"))
            {
                KontrolEt(await userManager.AddToRoleAsync(
                    testKullanici, "Uye"));
            }
        }

        private static void KontrolEt(IdentityResult sonuc)
        {
            if (!sonuc.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                    sonuc.Errors.Select(e => e.Description)));
            }
        }
    }
}