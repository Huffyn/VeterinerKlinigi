using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

public class Hizmet
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Hizmet adı")] public string Ad { get; set; } = "";
    [StringLength(300)] public string? Aciklama { get; set; }
    [Range(5, 480), Display(Name="Süre (dakika)")] public int Sure { get; set; } = 30;
    [Range(0, 1000000), Display(Name="Ücret (TL)")] public decimal Ucret { get; set; }
    public List<Veteriner> Veterinerler { get; set; } = [];
}
public class Veteriner
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Ad soyad")] public string AdSoyad { get; set; } = "";
    [Required, StringLength(200), Display(Name="Uzmanlık alanları")] public string Uzmanlik { get; set; } = "";
    public string KullaniciId { get; set; } = "";
    public IdentityUser? Kullanici { get; set; }
    public List<Hizmet> Hizmetler { get; set; } = [];
}
public class CalismaSaati
{
    public int Id { get; set; }
    public int? VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
    [Range(0,6)] public DayOfWeek Gun { get; set; }
    [DataType(DataType.Time)] public TimeOnly Baslangic { get; set; } = new(9,0);
    [DataType(DataType.Time)] public TimeOnly Bitis { get; set; } = new(17,0);
}
public class EvcilHayvan
{
    public int Id { get; set; }
    public string SahipId { get; set; } = "";
    public IdentityUser? Sahip { get; set; }
    [Required, StringLength(80)] public string Ad { get; set; } = "";
    [Required, StringLength(60), Display(Name="Tür")] public string Tur { get; set; } = "";
    [Required, StringLength(80), Display(Name="Irk")] public string Irk { get; set; } = "";
    [DataType(DataType.Date), Display(Name="Doğum tarihi")] public DateTime DogumTarihi { get; set; } = DateTime.Today;
    [Range(0.01, 1000), Display(Name="Kilo (kg)")] public double Kilo { get; set; }
}
public class AsiKaydi
{
    public int Id { get; set; }
    [Range(1,int.MaxValue), Display(Name="Evcil hayvan")] public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
    [Required, StringLength(100), Display(Name="Aşı adı")] public string AsiAdi { get; set; } = "";
    [DataType(DataType.Date), Display(Name="Yapıldığı tarih")] public DateTime YapildigiTarih { get; set; } = DateTime.Today;
    [DataType(DataType.Date), Display(Name="Sonraki doz")] public DateTime SonrakiDoz { get; set; } = DateTime.Today.AddYears(1);
}
public enum RandevuDurumu { Bekliyor, Onaylandi, Reddedildi, Tamamlandi }
public class Randevu
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int Sure { get; set; }
    public decimal Ucret { get; set; }
    public RandevuDurumu Durum { get; set; }
    [StringLength(2000)] public string? MuayeneNotu { get; set; }
}
public class McpToken
{
    public int Id { get; set; }
    public string KullaniciId { get; set; } = "";
    public IdentityUser? Kullanici { get; set; }
    public string Hash { get; set; } = "";
    public DateTime SonKullanim { get; set; }
}
public class VeterinerForm
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Ad soyad")] public string AdSoyad { get; set; } = "";
    [Required, StringLength(200), Display(Name="Uzmanlık alanları")] public string Uzmanlik { get; set; } = "";
    [Required, EmailAddress, Display(Name="Giriş e-postası")] public string Email { get; set; } = "";
    [DataType(DataType.Password), StringLength(100,MinimumLength=6), Display(Name="İlk şifre (yeni hesap için)")] public string? Password { get; set; }
    [MinLength(1,ErrorMessage="En az bir hizmet seçiniz."),Display(Name="Verdiği hizmetler")] public int[] HizmetIds { get; set; } = [];
}
public class RandevuForm
{
    public int Id { get; set; }
    [Range(1,int.MaxValue),Display(Name="Evcil hayvan")] public int EvcilHayvanId { get; set; }
    [Range(1,int.MaxValue),Display(Name="Hizmet")] public int HizmetId { get; set; }
    [Range(1,int.MaxValue),Display(Name="Veteriner hekim")] public int VeterinerId { get; set; }
    [Required,DataType(DataType.DateTime),Display(Name="Randevu tarihi ve saati")] public DateTime Baslangic { get; set; } = DateTime.Today.AddDays(1).AddHours(9);
}
public record VeterinerDto(int Id,string AdSoyad,string Uzmanlik, string[] Hizmetler);
public record SaatDto(int VeterinerId,string Veteriner,DateTime Baslangic,DateTime Bitis);
public record AsiDto(int Id,string Hayvan,string AsiAdi,DateTime YapildigiTarih,DateTime SonrakiDoz,bool Yaklasan);
public record RandevuDto(int Id,string Hayvan,string Hekim,string Hizmet,DateTime Baslangic,DateTime Bitis,int Sure,decimal Ucret,string Durum,string? MuayeneNotu);
public record RandevuSonuc(bool Basarili,string Mesaj,RandevuDto? Randevu = null);
