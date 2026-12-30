using Model;

namespace BLL;

public class AktifUyeKurali : IBasvuruKurali
{
    public void KontrolEt(Uye uye, Etkinlik etkinlik)
    {
        if (!uye.Aktif)
        {
            throw new Exception(
                "Pasif üyeler etkinliğe başvuramaz.");
        }
    }
}