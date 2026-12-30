using Model;
using MySqlConnector;

namespace DAL;

public class EtkinlikDeposu
{
    private Veritabani veritabani = new Veritabani();

    public List<Etkinlik> Listele()
    {
        List<Etkinlik> etkinlikler = new List<Etkinlik>();

        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "SELECT Id, Ad, Tarih, Kontenjan FROM Etkinlikler ORDER BY Tarih";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            using (MySqlDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    Etkinlik etkinlik = new Etkinlik();

                    etkinlik.Id = okuyucu.GetInt32("Id");
                    etkinlik.Ad = okuyucu.GetString("Ad");
                    etkinlik.Tarih = okuyucu.GetDateTime("Tarih");
                    etkinlik.Kontenjan = okuyucu.GetInt32("Kontenjan");

                    etkinlikler.Add(etkinlik);
                }
            }
        }

        return etkinlikler;
    }

    public void Ekle(Etkinlik etkinlik)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "INSERT INTO Etkinlikler (Ad, Tarih, Kontenjan) " +
                         "VALUES (@ad, @tarih, @kontenjan)";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", etkinlik.Ad);
                komut.Parameters.AddWithValue("@tarih", etkinlik.Tarih);
                komut.Parameters.AddWithValue("@kontenjan", etkinlik.Kontenjan);

                komut.ExecuteNonQuery();
            }
        }
    }

    public void Guncelle(Etkinlik etkinlik)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "UPDATE Etkinlikler SET Ad = @ad, " +
                         "Tarih = @tarih, Kontenjan = @kontenjan " +
                         "WHERE Id = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", etkinlik.Ad);
                komut.Parameters.AddWithValue("@tarih", etkinlik.Tarih);
                komut.Parameters.AddWithValue("@kontenjan", etkinlik.Kontenjan);
                komut.Parameters.AddWithValue("@id", etkinlik.Id);

                komut.ExecuteNonQuery();
            }
        }
    }

    public void Sil(int id)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "DELETE FROM Etkinlikler WHERE Id = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }

    public int BasvuruSayisi(int etkinlikId)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "SELECT COUNT(*) FROM Basvurular " +
                         "WHERE EtkinlikId = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", etkinlikId);

                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }
    }
}