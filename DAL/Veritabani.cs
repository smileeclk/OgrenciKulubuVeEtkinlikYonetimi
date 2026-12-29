using MySqlConnector;

namespace DAL;

public class Veritabani
{
    public MySqlConnection BaglantiOlustur()
    {
        string? kullanici = Environment.GetEnvironmentVariable("KULUP_KULLANICI");
        string? sifre = Environment.GetEnvironmentVariable("KULUP_SIFRE");

        if (string.IsNullOrEmpty(kullanici) || string.IsNullOrEmpty(sifre))
        {
            throw new Exception("Veritabanı bilgileri eksik.");
        }

        MySqlConnectionStringBuilder ayar = new MySqlConnectionStringBuilder();

        ayar.Server = "172.21.54.250";
        ayar.Port = 30306;
        ayar.Database = "db_" + kullanici;
        ayar.UserID = kullanici;
        ayar.Password = sifre;
        ayar.SslMode = MySqlSslMode.Preferred;

        return new MySqlConnection(ayar.ConnectionString);
    }
}