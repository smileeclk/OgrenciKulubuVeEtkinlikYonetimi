using Model;
using MySqlConnector;

namespace DAL;

public class BasvuruDeposu
{
    private Veritabani veritabani = new Veritabani();

    public List<Basvuru> Listele()
    {
        List<Basvuru> basvurular = new List<Basvuru>();

        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "SELECT b.Id, b.UyeId, b.EtkinlikId, " +
                         "b.BasvuruTarihi, u.AdSoyad AS UyeAdi, " +
                         "e.Ad AS EtkinlikAdi " +
                         "FROM Basvurular b " +
                         "INNER JOIN Uyeler u ON b.UyeId = u.Id " +
                         "INNER JOIN Etkinlikler e ON b.EtkinlikId = e.Id " +
                         "ORDER BY b.Id DESC";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            using (MySqlDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    Basvuru basvuru = new Basvuru();

                    basvuru.Id = okuyucu.GetInt32("Id");
                    basvuru.UyeId = okuyucu.GetInt32("UyeId");
                    basvuru.EtkinlikId = okuyucu.GetInt32("EtkinlikId");

                    basvuru.BasvuruTarihi =
                        okuyucu.GetDateTime("BasvuruTarihi");

                    basvuru.UyeAdi =
                        okuyucu.GetString("UyeAdi");

                    basvuru.EtkinlikAdi =
                        okuyucu.GetString("EtkinlikAdi");

                    basvurular.Add(basvuru);
                }
            }
        }

        return basvurular;
    }

    public bool BasvuruVarMi(int uyeId, int etkinlikId)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "SELECT COUNT(*) FROM Basvurular " +
                         "WHERE UyeId = @uyeId " +
                         "AND EtkinlikId = @etkinlikId";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@uyeId", uyeId);
                komut.Parameters.AddWithValue("@etkinlikId", etkinlikId);

                int sayi = Convert.ToInt32(komut.ExecuteScalar());

                return sayi > 0;
            }
        }
    }

    public void Ekle(Basvuru basvuru)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            using (MySqlTransaction islem = baglanti.BeginTransaction())
            {
                string sql = "SELECT Kontenjan FROM Etkinlikler " +
                             "WHERE Id = @id FOR UPDATE";

                using (MySqlCommand komut =
                    new MySqlCommand(sql, baglanti, islem))
                {
                    komut.Parameters.AddWithValue("@id", basvuru.EtkinlikId);

                    object? sonuc = komut.ExecuteScalar();

                    if (sonuc == null)
                    {
                        throw new Exception("Etkinlik bulunamadı.");
                    }

                    int kontenjan = Convert.ToInt32(sonuc);

                    komut.CommandText =
                        "SELECT COUNT(*) FROM Basvurular " +
                        "WHERE EtkinlikId = @id";

                    int sayi = Convert.ToInt32(komut.ExecuteScalar());

                    if (sayi >= kontenjan)
                    {
                        throw new Exception("Etkinlik kontenjanı dolmuştur.");
                    }
                }

                string ekleSql = "INSERT INTO Basvurular " +
                                 "(UyeId, EtkinlikId) " +
                                 "VALUES (@uyeId, @etkinlikId)";

                using (MySqlCommand komut =
                    new MySqlCommand(ekleSql, baglanti, islem))
                {
                    komut.Parameters.AddWithValue(
                        "@uyeId", basvuru.UyeId);

                    komut.Parameters.AddWithValue(
                        "@etkinlikId", basvuru.EtkinlikId);

                    komut.ExecuteNonQuery();
                }

                islem.Commit();
            }
        }
    }

    public void Iptal(int id)
    {
        using (MySqlConnection baglanti = veritabani.BaglantiOlustur())
        {
            baglanti.Open();

            string sql = "DELETE FROM Basvurular WHERE Id = @id";

            using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }
}