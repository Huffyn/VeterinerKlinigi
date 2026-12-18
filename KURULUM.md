# Yerel projeye ekleme

1. Visual Studio'yu kapatın. Mevcut ana proje klasörünün bir yedeğini alın.
2. ZIP'i farklı bir klasöre çıkartın. Çıkan WebApplication1 klasörünün içindeki dosyaları (README.md, WebApplication1.slnx, WebApplication1 alt klasörü) mevcut .git ve .slnx bulunan ana klasöre kopyalayın. Üzerine yazmayı onaylayın. .git ve VeterinerKlinigi.db dosyanızı silmeyin.
3. Visual Studio'da çözümü yeniden açın. NuGet paketlerinin yüklenmesini bekleyin, Ctrl+Shift+B ile derleyin.
4. Paket Yöneticisi Konsolu: Add-Migration KlinikModel -OutputDir Data/Migrations; sonra Update-Database.
5. User Secrets dosyanızdaki AdminPassword değerini koruyun; örnek veteriner için VetPassword ekleyin.
6. HTTPS profiliyle çalıştırın. README kurulum adımlarını ve test listesini izleyin. Ekran görüntülerini ekleyin; README'deki görsel yorumunu kaldırın.
7. Git Değişiklikleri penceresinden commit ve push yapın. GitHub'da migration dosyaları, README ve görsellerin olduğunu, .db ve gizli dosyaların olmadığını doğrulayın. SABİS için verilen üç satırlık txt dosyasını kullanın.
