using DAL;
using Model;

namespace BLL;

public class MukerrerBasvuruKurali : IBasvuruKurali
{
    private BasvuruDeposu depo = new BasvuruDeposu();

    public void KontrolEt(Uye uye, Etkinlik etkinlik)
    {
        if (depo.BasvuruVarMi(uye.Id, etkinlik.Id))
        {
            throw new Exception(
                "Bu üye etkinliğe daha önce başvurmuştur.");
        }
    }
}