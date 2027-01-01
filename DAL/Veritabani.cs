using MySqlConnector;

namespace DAL;

public class Veritabani
{
    public MySqlConnection BaglantiOlustur()
    {
        string? kullanici =
            Environment.GetEnvironmentVariable("KULUP_KULLANICI");

        string? sifre =
            Environment.GetEnvironmentVariable("KULUP_SIFRE");

        string? sunucu =
            Environment.GetEnvironmentVariable("KULUP_SUNUCU");

        string? port =
            Environment.GetEnvironmentVariable("KULUP_PORT");

        if (string.IsNullOrWhiteSpace(kullanici) ||
            string.IsNullOrEmpty(sifre) ||
            string.IsNullOrWhiteSpace(sunucu) ||
            !ushort.TryParse(port, out ushort portNo) ||
            portNo == 0)
        {
            throw new Exception(
                "Veritabanı bağlantı bilgileri eksik veya hatalı.");
        }

        MySqlConnectionStringBuilder ayar =
            new MySqlConnectionStringBuilder();

        ayar.Server = sunucu.Trim();
        ayar.Port = portNo;
        ayar.Database = "db_" + kullanici;
        ayar.UserID = kullanici;
        ayar.Password = sifre;
        ayar.SslMode = MySqlSslMode.Preferred;

        return new MySqlConnection(ayar.ConnectionString);
    }
}