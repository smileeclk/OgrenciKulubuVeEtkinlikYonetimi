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
            return uyeler;

        List<Uye> aktifUyeler = new List<Uye>();
        foreach (Uye uye in uyeler)
        {
            if (uye.Aktif)
                aktifUyeler.Add(uye);
        }
        return aktifUyeler;
    }
}
