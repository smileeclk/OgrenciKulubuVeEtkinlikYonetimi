using DAL;
using Model;

namespace BLL;

public class KontenjanKurali : IBasvuruKurali
{
    private EtkinlikDeposu depo = new EtkinlikDeposu();

    public void KontrolEt(Uye uye, Etkinlik etkinlik)
    {
        int sayi = depo.BasvuruSayisi(etkinlik.Id);

        if (sayi >= etkinlik.Kontenjan)
        {
            throw new Exception(
                "Etkinlik kontenjanı dolmuştur.");
        }
    }
}