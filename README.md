# Öğrenci Kulübü ve Etkinlik Yönetimi

G11 · İsmail Hakkı Çalık

Kulüp yöneticisinin üyeleri listelemesi, etkinlik oluşturması ve başvuruları takip etmesi amaçlanıyor.
İlk sürümde örnek üye listesi ve aktif üye filtresi çalışır. Veriler geçicidir.

## Çalıştırma
Windows üzerinde Visual Studio 2026, .NET masaüstü geliştirme iş yükü ve .NET 8 SDK gerekir.
Kulup.sln dosyasını açın. UI projesini başlangıç projesi seçip F5 ile çalıştırın.
Bu sürüm MySQL gerektirmez.

## Kodun akışı
- Model projesindeki Uye, Etkinlik ve Basvuru sınıfları verileri tanımlar. Basvuru, üye ve etkinlik kimliklerini birlikte tutar.
- UI içinde UyeFormu, kutunun seçili olup olmadığını UyeServisi sınıfına iletir.
- BLL içinde UyeServisi, DAL içindeki UyeDeposu sınıfından üyeleri alır. Filtre açıksa foreach ile üyeleri gezer ve aktif olanları yeni listeye ekler.
- Form dönen listeyi tabloda gösterir.

## Kontrol
İlk açılışta üç üye görünmeli. Sadece aktif üyeler seçildiğinde Deniz ve Ada kalmalı.
İşaret kaldırıldığında Ege tekrar görünmeli.

## Planlanan başvuru kuralları
1. Bir kişilik atölyeye Deniz kaydolduğunda Ada'nın başvurusu reddedilir.
2. Yer olsa bile Deniz aynı etkinliğe ikinci kez kaydolamaz.

## Kaynaklar
NYP 11. hafta Emanet örneği katman ayrımı için incelendi. İlk çözüm, örnek kod ve filtre kontrolü OpenAI Codex desteğiyle hazırlandı.
