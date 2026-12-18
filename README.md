# PatiKliniği – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci numarası:** G211210009  
**Adı soyadı:** Hasan Buğra USLU  
**Ders grubu:** Bireysel çalışma (ders grubu bilgisi belirtilmedi)  
**GitHub:** https://github.com/Huffyn/VeterinerKlinigi

## Proje hakkında

PatiKliniği, tek bir veteriner kliniğinde hekim, hizmet, çalışma saati, evcil hayvan, aşı ve randevu takibi için geliştirilen ASP.NET Core MVC uygulamasıdır. Üyeler kendi hayvanlarını kaydeder, randevu alır ve sağlık geçmişini görür. Hekimler kendilerine ait randevuları yönetir. Admin klinik verilerini ve raporları yönetir.

## Kurulum ve çalıştırma

Gereksinimler: Visual Studio, .NET 10 SDK ve NuGet erişimi. Veritabanı SQLite kullanır. MCP testi için ayrıca Node.js ve npm gerekir.

1. `WebApplication1.slnx` dosyasını açın. NuGet paketlerini geri yükleyin.
2. Projenin Paket Yöneticisi Konsolunda (varsayılan proje WebApplication1):
   ```powershell
   Update-Database
   ```
   InitialCreate ve KlinikModel migration dosyaları projede bulunur. Yeni bir migration oluşturmaya gerek yoktur. Uygulama da başlangıçta bekleyen migration işlemlerini uygular.
3. Projenin **Manage User Secrets / Kullanıcı Gizli Dizilerini Yönet** seçeneğini kullanarak ödevde belirtilen admin şifresini `AdminPassword` anahtarı altında ayarlayın. Örnek hekim hesabının ilk parolasını da `VetPassword` altında belirleyebilirsiniz. Bu değerler GitHub'a konmaz. Geliştirme ortamına özel şifre kuralı ödevde belirtilen kısa admin parolası içindir; internet üzerinde gerçek bir yayına uygun değildir.
4. HTTPS profilinde uygulamayı başlatın. Varsayılan yerel adres `https://localhost:7196`.
5. Admin hesabı: G211210009@sakarya.edu.tr (ödevdeki parola). İsteğe bağlı geliştirme örnek hekimi: veteriner@example.com (belirlediğiniz VetPassword). İlk açılışta geliştirme ortamında örnek hizmetler ile Pazartesi-Cumartesi 09:00–17:00 klinik saatleri eklenir. Örnek hekim yoksa admin panelinden bir hekim hesabı oluşturup müsaitlik saatlerini girin.
6. Üye olarak Kayıt Ol sayfasından yeni hesap oluşturun. Kayıt otomatik olarak Uye rolü verir. Hayvan kaydı oluşturup uygun saatlerden randevu alın.

## Teknolojiler

- C#, ASP.NET Core MVC (.NET 10), ASP.NET Core Identity
- Entity Framework Core, Code First, SQLite, Migration, LINQ
- Bootstrap 5, Razor, HTML, CSS, JavaScript/jQuery, istemci ve sunucu validation
- REST API (DTO'lar ve HTTP durum kodları)
- ModelContextProtocol.AspNetCore (HTTP MCP sunucusu)

## Roller ve yetkiler

| Rol | Yetki |
|---|---|
| Admin | Hizmet, hekim, çalışma saati, hayvan, aşı ve randevu yönetimi; raporlar |
| Veteriner | Kendi randevularını görme, onay/red, tamamlanmış muayeneye not; kendisine atanmış hayvanların aşı takibi |
| Uye | Kendi hayvanlarını ekleme/düzenleme/silme, kendi randevularını oluşturma ve uygun durumlarda değiştirme/silme; kendi aşı kayıtlarını okuma ve MCP erişimi |

Randevular Bekliyor durumunda oluşturulur. Hizmet süresi ve ücreti randevuda saklanır. Hekim ve klinik müsaitliği, önceki randevuların başlangıç/bitiş süreleri ve hayvanın diğer randevuları kontrol edilir. Reddedilen randevular saati bloke etmez. Sahiplik kontrolü sunucu tarafında yapılır; URL'de başka bir kullanıcının kayıt ID'sini yazmak erişim vermez. Tek süreçli SQLite uygulamasında randevu oluşturma ve güncelleme aynı kilitle seri hale getirilmiştir. Geçmiş kaydı olan ana varlıklar silinerek veri kaybına yol açılmaz.

## Veritabanı – ER diyagramı

```mermaid
erDiagram
  AspNetUsers ||--o{ AspNetUserRoles : sahip
  AspNetRoles ||--o{ AspNetUserRoles : rol
  AspNetUsers ||--o| Veterinerler : hekim_hesabi
  AspNetUsers ||--o{ EvcilHayvanlar : sahip
  AspNetUsers ||--o{ McpTokenleri : erisim
  Veterinerler ||--o{ HizmetVeteriner : sunar
  Hizmetler ||--o{ HizmetVeteriner : atanir
  Veterinerler o|--o{ CalismaSaatleri : musaitlik
  EvcilHayvanlar ||--o{ AsiKayitlari : asi
  EvcilHayvanlar ||--o{ Randevular : hasta
  Veterinerler ||--o{ Randevular : hekim
  Hizmetler ||--o{ Randevular : hizmet
  HizmetVeteriner {
    int HizmetlerId PK,FK
    int VeterinerlerId PK,FK
  }
  McpTokenleri {
    int Id PK
    string KullaniciId FK
    string Hash
    datetime SonKullanim
  }
  Hizmetler {
    int Id PK
    string Ad
    string Aciklama
    int Sure
    decimal Ucret
  }
  Veterinerler {
    int Id PK
    string AdSoyad
    string Uzmanlik
    string KullaniciId FK
  }
  CalismaSaatleri {
    int Id PK
    int VeterinerId FK
    int Gun
    time Baslangic
    time Bitis
  }
  EvcilHayvanlar {
    int Id PK
    string SahipId FK
    string Ad
    string Tur
    string Irk
    datetime DogumTarihi
    double Kilo
  }
  AsiKayitlari {
    int Id PK
    int EvcilHayvanId FK
    string AsiAdi
    datetime YapildigiTarih
    datetime SonrakiDoz
  }
  Randevular {
    int Id PK
    int EvcilHayvanId FK
    int VeterinerId FK
    int HizmetId FK
    datetime Baslangic
    datetime Bitis
    int Sure
    decimal Ucret
    int Durum
    string MuayeneNotu
  }
```

Çalışma saatinde VeterinerId boşsa saat kliniğe, doluysa ilgili veterinere aittir. Hizmet ve Veteriner arasında çoktan çoğa ilişki vardır. Randevudaki ücret ve süre hizmetin randevu alındığı andaki değeridir. MCP anahtarının kendisi değil, SHA-256 özeti ve geçerlilik tarihi tutulur.

## REST API

| Yöntem | Uç | Erişim |
|---|---|---|
| GET | /api/veterinerler?hizmetId=1 | Genel |
| GET | /api/uygun-saatler?hizmetId=1&tarih=2026-12-19 | Genel |
| GET | /api/hayvanlar/1/asilar | Üye Bearer anahtarı, kendi hayvanı |
| GET | /api/randevular/1 | Üye Bearer anahtarı, kendi randevusu |
| POST | /api/randevular | Üye Bearer anahtarı, kendi hayvanına randevu |

API, entity nesneleri yerine DTO döndürür; geçersiz veride 400, bulunmayan kayıtta 404, yetkisiz istekte 401/403 ve başarılı oluşturma işleminde 201 kullanır. Hekim/hizmet filtreleme ve uygun saat sorgusunda LINQ kullanılır. Randevu formundaki uygun saatler aynı API'den JavaScript ile alınır.

Örnek istek (temsili kimlikler ve tarih):

```http
GET /api/uygun-saatler?hizmetId=1&tarih=2026-12-19
```

Örnek 200 yanıtı (veritabanındaki müsaitlik durumuna göre değişir):

```json
[
  {
    "veterinerId": 1,
    "veteriner": "Dr. Deniz Yılmaz",
    "baslangic": "2026-12-19T09:00:00",
    "bitis": "2026-12-19T09:30:00"
  }
]
```

Örnek randevu oluşturma isteği:

```http
POST /api/randevular
Authorization: Bearer <uyeye_ait_anahtar>
Content-Type: application/json

{"evcilHayvanId":1,"hizmetId":1,"veterinerId":1,"baslangic":"2026-12-19T09:00:00"}
```

## MCP entegrasyonu

Streamable HTTP endpoint: `https://localhost:7196/mcp`. MCP araçları ve REST API/MVC ortak `KlinikService` iş katmanını kullanır.

| Araç | Parametreler | İşlev |
|---|---|---|
| uygun_saatler | hizmetId, tarih (yyyy-MM-dd) | Uygun hekim ve saatleri listeler |
| asi_takvimi | hayvanAdi | Yalnızca üyenin kendi hayvanının aşılarını listeler |
| randevu_olustur | evcilHayvanId, hizmetId, veterinerId, baslangic (yyyy-MM-dd HH:mm) | Bekliyor durumunda randevu oluşturur veya çakışmayı bildirir |

### MCP Inspector ile test

Testler MCP Inspector 2.20.0 sürümünün komut satırı istemcisiyle gerçekleştirilmiştir.

1. Uygulamayı HTTPS profiliyle çalıştırın ve üye hesabına giriş yapın. **MCP → Yeni anahtar üret** yoluyla üyeye ait anahtarı kopyalayın. Anahtar 7 gün geçerlidir; aynı hesap için yeni anahtar üretmek eskisini iptal eder.
2. Windows Komut İstemi'nde aşağıdaki işlemleri uygulayın. Anahtarı komut istemi sorduğunda girin; gerçek anahtarı kod deposuna yazmayın.

```cmd
dotnet dev-certs https --trust
set NODE_USE_SYSTEM_CA=1
set /p KLINIK_TOKEN=Anahtari girin:
```

3. Sunucunun araçlarını listeleyin:

```cmd
npx @modelcontextprotocol/inspector --cli https://localhost:7196/mcp --transport http --header "Authorization: Bearer %KLINIK_TOKEN%" --method tools/list
```

4. Örnek bir aşı sorgusu yapın (Pamuk adlı hayvan üye hesabına kayıtlı olmalıdır):

```cmd
npx @modelcontextprotocol/inspector --cli https://localhost:7196/mcp --transport http --header "Authorization: Bearer %KLINIK_TOKEN%" --method tools/call --tool-name asi_takvimi --tool-arg hayvanAdi=Pamuk
```

Testte dönen metin içindeki aşı bilgileri:

```json
{
  "Id": 1,
  "Hayvan": "Pamuk",
  "AsiAdi": "Karma aşı",
  "YapildigiTarih": "2026-12-18T00:00:00",
  "SonrakiDoz": "2027-12-18T00:00:00",
  "Yaklasan": false
}
```

Diğer iki araç da aynı istemciyle çağrılmıştır. Aşağıdaki komutlar 18 Aralık 2026 tarihindeki test senaryosunu örnekler; sonraki denemelerde gelecekteki uygun bir tarih, boş saat ve mevcut kayıt ID'leri seçilmelidir.

```cmd
npx @modelcontextprotocol/inspector --cli https://localhost:7196/mcp --transport http --header "Authorization: Bearer %KLINIK_TOKEN%" --method tools/call --tool-name uygun_saatler --tool-arg hizmetId=1 --tool-arg tarih=2026-12-19
```

```cmd
npx @modelcontextprotocol/inspector --cli https://localhost:7196/mcp --transport http --header "Authorization: Bearer %KLINIK_TOKEN%" --method tools/call --tool-name randevu_olustur --tool-arg evcilHayvanId=1 --tool-arg hizmetId=1 --tool-arg veterinerId=1 --tool-arg "baslangic=2026-12-19 11:00"
```

Testler tamamlandıktan sonra MCP sayfasından erişim anahtarı iptal edilebilir. Komut İstemi'ndeki geçici değişkeni temizlemek için:

```cmd
set KLINIK_TOKEN=
```

CLI üzerinden bağlantı ve üç araç çağrısı başarılı olmuştur. MCP Inspector'ın tarayıcı arayüzündeki bağlantı sorunu çözülmediği için raporda çalışan CLI istemcisi kullanılmıştır.

## Ekran görüntüleri

### Yönetim paneli

![Admin paneli](docs/screenshots/admin.png)

### Evcil hayvanlar

![Evcil hayvanlar](docs/screenshots/hayvan.png)

### Randevular

![Randevular](docs/screenshots/randevu.png)

### Aşı takvimi

![Aşı takvimi](docs/screenshots/asi.png)

### REST API

![REST API JSON yanıtı](docs/screenshots/api.png)

### MCP Inspector – aşı sorgusu

![MCP Inspector ile aşı takvimi çağrısı](docs/screenshots/mcp.png)

## Test sonuçları

| Test | Sonuç |
|---|---|
| Derleme, migration ve veritabanının güncellenmesi | Başarılı |
| Admin, veteriner ve üye oturumları | Başarılı |
| Üye kaydı, hayvan ve randevu oluşturma | Başarılı |
| Çakışan randevunun reddedilmesi | Başarılı |
| Veterinerin randevuyu onaylaması, aşı kaydı eklemesi | Başarılı |
| Üyenin aşı geçmişini görüntülemesi | Başarılı |
| İkinci üyenin başka üyeye ait randevu detayına erişiminin engellenmesi | Başarılı (404) |
| REST API üzerinden veterinerler ve uygun saatlerin listelenmesi | Başarılı |
| MCP araçlarını listeleme, üç aracın çağrılması, MCP üzerinden randevu oluşturma | Başarılı (CLI) |
| Muayene notu, tüm CRUD senaryoları ve MCP'de ikinci üye ile veri erişimi | Kodda uygulanmış; ayrı ayrı uçtan uca doğrulanmamıştır |

### Güvenlik ve kullanım sınırları

Bu proje yerel eğitim amaçlı geliştirilmiştir. Geliştirme ortamında ödev için tanımlanan kısa admin şifresiyle çalışılabilir; gerçek bir üretim ortamında güçlü şifreler ve uygun güvenlik ayarları kullanılmalıdır. Kullanıcı parolaları, erişim anahtarları ve yerel veritabanı deposa eklenmemelidir.
