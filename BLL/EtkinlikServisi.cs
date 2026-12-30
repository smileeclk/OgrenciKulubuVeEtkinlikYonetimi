using DAL;
using Model;

namespace BLL;

public class EtkinlikServisi
{
    private EtkinlikDeposu depo = new EtkinlikDeposu();

    public List<Etkinlik> Listele()
    {
        return depo.Listele();
    }

    public void Ekle(Etkinlik etkinlik)
    {
        EtkinlikKontrol(etkinlik);

        depo.Ekle(etkinlik);
    }

    public void Guncelle(Etkinlik etkinlik)
    {
        if (etkinlik.Id <= 0)
        {
            throw new Exception("Lütfen bir etkinlik seçiniz.");
        }

        EtkinlikKontrol(etkinlik);

        int basvuruSayisi = depo.BasvuruSayisi(etkinlik.Id);

        if (etkinlik.Kontenjan < basvuruSayisi)
        {
            throw new Exception(
                "Kontenjan mevcut başvuru sayısından az olamaz.");
        }

        depo.Guncelle(etkinlik);
    }

    public void Sil(int id)
    {
        if (id <= 0)
        {
            throw new Exception("Lütfen bir etkinlik seçiniz.");
        }

        if (depo.BasvuruSayisi(id) > 0)
        {
            throw new Exception(
                "Başvurusu bulunan etkinlik silinemez.");
        }

        depo.Sil(id);
    }

    private void EtkinlikKontrol(Etkinlik etkinlik)
    {
        if (string.IsNullOrWhiteSpace(etkinlik.Ad))
        {
            throw new Exception("Etkinlik adı boş bırakılamaz.");
        }

        if (etkinlik.Ad.Length > 100)
        {
            throw new Exception(
                "Etkinlik adı 100 karakteri geçemez.");
        }

        if (etkinlik.Kontenjan <= 0)
        {
            throw new Exception(
                "Kontenjan sıfırdan büyük olmalıdır.");
        }
    }
}