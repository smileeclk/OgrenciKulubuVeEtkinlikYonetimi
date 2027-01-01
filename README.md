# Öğrenci Kulübü ve Etkinlik Yönetimi

**G11 · İsmail Hakkı Çalık · IYZ2209**  
[Proje panosu](https://github.com/users/smileeclk/projects/1/views/1) · [Proje raporu ve şemalar](docs/Proje_Raporu.pdf) · [Bireysel katkı](docs/Katki.md)

Kulüp yöneticisi üyeleri ve etkinlikleri düzenler, başvuru alır ve iptal eder. Ana sayfada kayıt sayıları ile bugün ve sonraki günlerin etkinlikleri görünür.

## Kurulum

1. Windows üzerinde Visual Studio'ya **.NET masaüstü geliştirme** iş yükünü ve .NET 8 SDK'yı kurun. Uygulama C# Windows Forms, MySQL 8.0 (8.0.46 ile kullanıldı) ve NuGet üzerinden MySqlConnector 2.6.1 kullanır.
2. Üniversite sunucusu için gerekli VPN bağlantısını açın. MySQL hesabınıza ait boş `db_<kullanıcı>` veritabanını seçin. Tabloları oluşturmak için [Kurulum.sql](Database/Kurulum.sql) dosyasını çalıştırın. Mevcut kurulu veritabanında bu adımı atlayın.
3. Boş kurulumda isteğe bağlı olarak [OrnekVeriler.sql](Database/OrnekVeriler.sql) dosyasını **bir kez** çalıştırın. Beş üye ve üç etkinlik ekler. Tekrar çalıştırırsanız kayıtlar çoğalır. Etkinlik tarihleri geçmişse ana sayfada görmek için ileri tarihli örnek bir etkinlik ekleyin.
4. Windows'ta **Hesabınız için ortam değişkenlerini düzenleyin** ekranını açın. Kullanıcı değişkenlerine aşağıdaki dört değeri ekleyin. [Boş örnek](docs/Ortam.example.txt) yalnızca alan adlarını gösterir, uygulama dosyayı okumaz.

| Değişken | Değer |
|---|---|
| `KULUP_SUNUCU` | Yetkili MySQL sunucusunun adresi |
| `KULUP_PORT` | MySQL bağlantı portu (phpMyAdmin web portundan farklıdır) |
| `KULUP_KULLANICI` | MySQL kullanıcı adı, db_ öneki olmadan |
| `KULUP_SIFRE` | MySQL parolası |

5. Visual Studio'yu tamamen kapatıp açın. `Kulup.sln` çözümünü açın, NuGet paketlerini geri yükleyin, UI projesini başlangıç projesi seçin. Ctrl+Shift+B ile derleyin ve F5 ile çalıştırın.

## Kullanım

- **Üyeler** ekranında ad ve bölüm girerek aktif bir örnek üye ekleyin. Arama kutusu ad ve bölümde arar. Satıra tıklayarak bilgileri düzenleyin.
- **Etkinlikler** ekranında gelecek tarihli, pozitif kontenjanlı bir etkinlik oluşturun. Yaklaşan etkinlik filtresi bugünün tamamını kapsar.
- **Başvurular** ekranında üyeyi ve etkinliği seçip **Başvuru Yap** düğmesine basın. Yenile ile kalıcılığı kontrol edin. Bir satır seçerek ilgili başvuruyu iptal edebilirsiniz.
- Pasif üyeler, tekrarlı başvurular ve dolu etkinliğe yeni başvurular engellenir. Bağlantı hatasında VPN'i, ortam değişkenlerini ve tablo adlarını kontrol edin.

## Mimari

UI formları BLL servislerini çağırır. BLL doğrulamaları yürütür, DAL parametreli SQL ile MySQL'e erişir. Model katmanı ortak veri tiplerini içerir. Sınıf ve tablo ilişkileri raporun ikinci sayfasındadır.

## Kaynaklar ve geliştirme desteği

NYP 11. hafta Emanet örneğinden katman ayrımı için yararlanıldı. OpenAI ChatGPT/Codex, kod taslakları, arayüz, test senaryoları ve dokümantasyon için kullanıldı. Uygulama kontrolleri öğrenci tarafından gerçekleştirildi.
