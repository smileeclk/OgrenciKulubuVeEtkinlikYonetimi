using Model;
using MySqlConnector;

namespace DAL;

public class UyeDeposu
{
    private Veritabani veritabani = new Veritabani();

    public List<Uye> Listele()
    {
        List<Uye> uyeler = new List<Uye>();

        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "SELECT Id, AdSoyad, Bolum, Aktif FROM Uyeler ORDER BY Id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            using (MySqlDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    Uye uye = new Uye();

                    uye.Id = okuyucu.GetInt32("Id");
                    uye.AdSoyad = okuyucu.GetString("AdSoyad");
                    uye.Bolum = okuyucu.GetString("Bolum");
                    uye.Aktif = okuyucu.GetBoolean("Aktif");

                    uyeler.Add(uye);
                }
            }
        }

        return uyeler;
    }

    public void Ekle(Uye uye)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "INSERT INTO Uyeler (AdSoyad, Bolum, Aktif) " +
                         "VALUES (@adSoyad, @bolum, @aktif)";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@adSoyad", uye.AdSoyad);
                komut.Parameters.AddWithValue("@bolum", uye.Bolum);
                komut.Parameters.AddWithValue("@aktif", uye.Aktif);

                komut.ExecuteNonQuery();
            }
        }
    }

    public void Guncelle(Uye uye)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "UPDATE Uyeler SET AdSoyad = @adSoyad, " +
                         "Bolum = @bolum, Aktif = @aktif WHERE Id = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@adSoyad", uye.AdSoyad);
                komut.Parameters.AddWithValue("@bolum", uye.Bolum);
                komut.Parameters.AddWithValue("@aktif", uye.Aktif);
                komut.Parameters.AddWithValue("@id", uye.Id);

                komut.ExecuteNonQuery();
            }
        }
    }

    public void Sil(int id)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "DELETE FROM Uyeler WHERE Id = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }
}