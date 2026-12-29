using DAL;
using Model;

namespace BLL;

public class UyeServisi
{
    private UyeDeposu depo = new UyeDeposu();

    public List<Uye> Listele(bool sadeceAktif)
    {
        List<Uye> uyeler = depo.Listele();

        if (!sadeceAktif)
        {
            return uyeler;
        }

        List<Uye> aktifUyeler = new List<Uye>();

        foreach (Uye uye in uyeler)
        {
            if (uye.Aktif)
            {
                aktifUyeler.Add(uye);
            }
        }

        return aktifUyeler;
    }

    public void Ekle(Uye uye)
    {
        UyeKontrol(uye);
        depo.Ekle(uye);
    }

    public void Guncelle(Uye uye)
    {
        if (uye.Id <= 0)
        {
            throw new Exception("Lütfen bir üye seçiniz.");
        }

        UyeKontrol(uye);
        depo.Guncelle(uye);
    }

    public void Sil(int id)
    {
        if (id <= 0)
        {
            throw new Exception("Lütfen bir üye seçiniz.");
        }

        depo.Sil(id);
    }

    private void UyeKontrol(Uye uye)
    {
        if (string.IsNullOrWhiteSpace(uye.AdSoyad))
        {
            throw new Exception("Ad soyad boş bırakılamaz.");
        }

        if (string.IsNullOrWhiteSpace(uye.Bolum))
        {
            throw new Exception("Bölüm boş bırakılamaz.");
        }

        if (uye.AdSoyad.Length > 100 || uye.Bolum.Length > 100)
        {
            throw new Exception("Alanlar 100 karakteri geçemez.");
        }
    }
}