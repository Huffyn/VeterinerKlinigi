using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
    public DbSet<CalismaSaati> CalismaSaatleri => Set<CalismaSaati>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<McpToken> McpTokenleri => Set<McpToken>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Veteriner>().HasIndex(x => x.KullaniciId).IsUnique();
        b.Entity<Veteriner>().HasOne(x=>x.Kullanici).WithMany().HasForeignKey(x=>x.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EvcilHayvan>().HasOne(x=>x.Sahip).WithMany().HasForeignKey(x=>x.SahipId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<McpToken>().HasIndex(x=>x.Hash).IsUnique();
        b.Entity<McpToken>().HasOne(x=>x.Kullanici).WithMany().HasForeignKey(x=>x.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Randevu>().HasIndex(x=>new{x.VeterinerId,x.Baslangic,x.Bitis});
        b.Entity<Randevu>().HasOne(x=>x.Veteriner).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Randevu>().HasOne(x=>x.Hizmet).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Randevu>().HasOne(x=>x.EvcilHayvan).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<AsiKaydi>().HasOne(x=>x.EvcilHayvan).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<CalismaSaati>().HasOne(x=>x.Veteriner).WithMany().OnDelete(DeleteBehavior.Cascade);
        b.Entity<Hizmet>().Property(x=>x.Ucret).HasPrecision(10,2);
        b.Entity<Randevu>().Property(x=>x.Ucret).HasPrecision(10,2);
    }
}
