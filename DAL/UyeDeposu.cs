using Model;

namespace DAL;

public class UyeDeposu
{
    public List<Uye> Listele()
    {
        // İlk sürümde veriler bellekte tutuluyor.
        List<Uye> uyeler = new List<Uye>();
        uyeler.Add(new Uye { Id = 1, AdSoyad = "Deniz Örnek", Bolum = "YBS", Aktif = true });
        uyeler.Add(new Uye { Id = 2, AdSoyad = "Ege Örnek", Bolum = "İşletme", Aktif = false });
        uyeler.Add(new Uye { Id = 3, AdSoyad = "Ada Örnek", Bolum = "YBS", Aktif = true });
        return uyeler;
    }
}
