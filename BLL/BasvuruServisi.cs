using DAL;
using Model;

namespace BLL;

public class BasvuruServisi
{
    private BasvuruDeposu depo = new BasvuruDeposu();

    private List<IBasvuruKurali> kurallar =
        new List<IBasvuruKurali>();

    public BasvuruServisi()
    {
        kurallar.Add(new AktifUyeKurali());
        kurallar.Add(new MukerrerBasvuruKurali());
        kurallar.Add(new KontenjanKurali());
    }

    public List<Basvuru> Listele()
    {
        return depo.Listele();
    }

    public void Ekle(Uye uye, Etkinlik etkinlik)
    {
        if (uye == null || uye.Id <= 0)
        {
            throw new Exception("Lütfen bir üye seçiniz.");
        }

        if (etkinlik == null || etkinlik.Id <= 0)
        {
            throw new Exception("Lütfen bir etkinlik seçiniz.");
        }

        foreach (IBasvuruKurali kural in kurallar)
        {
            kural.KontrolEt(uye, etkinlik);
        }

        Basvuru basvuru = new Basvuru();

        basvuru.UyeId = uye.Id;
        basvuru.EtkinlikId = etkinlik.Id;

        depo.Ekle(basvuru);
    }

    public void Iptal(int id)
    {
        if (id <= 0)
        {
            throw new Exception(
                "Lütfen bir başvuru seçiniz.");
        }

        depo.Iptal(id);
    }
}