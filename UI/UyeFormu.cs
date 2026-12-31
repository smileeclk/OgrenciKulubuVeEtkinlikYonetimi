using BLL;
using Model;
using System.Linq;

namespace UI;

public partial class UyeFormu : Form
{
    private UyeServisi servis = new UyeServisi();

    private int secilenId = 0;

    private List<Uye> tumUyeler = new List<Uye>();

    public UyeFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    // Üyeleri veritabanından getirir
    private void ListeyiYenile()
    {
        try
        {
            tumUyeler = servis.Listele(false);

            Filtrele();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Liste yüklenemedi. VPN bağlantınızı kontrol edin.");
        }
    }

    // Arama ve aktif üye filtresi
    private void Filtrele()
    {
        string aranan = txtAra.Text.Trim();

        List<Uye> sonuc = tumUyeler
            .Where(u => !chkAktif.Checked || u.Aktif)
            .Where(u =>
                u.AdSoyad.Contains(aranan,
                    StringComparison.CurrentCultureIgnoreCase)
                ||
                u.Bolum.Contains(aranan,
                    StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        tablo.DataSource = sonuc;
        tablo.Columns["Id"].DisplayIndex = 0;

        tablo.Columns["Id"].HeaderText = "ID";
        tablo.Columns["AdSoyad"].HeaderText = "Ad Soyad";
        tablo.Columns["Bolum"].HeaderText = "Bölüm";
        tablo.Columns["Aktif"].HeaderText = "Aktif";

        tablo.Columns["Id"].FillWeight = 40;
        tablo.Columns["AdSoyad"].FillWeight = 150;
        tablo.Columns["Bolum"].FillWeight = 120;
        tablo.Columns["Aktif"].FillWeight = 60;

        lblSayi.Text = "Üye Sayısı: " + sonuc.Count;

        Temizle();
    }

    // Bilgi giriş alanlarını temizler
    private void Temizle()
    {
        txtAdSoyad.Clear();
        txtBolum.Clear();

        chkUyeAktif.Checked = true;

        secilenId = 0;

        tablo.ClearSelection();
    }

    // Üye ekleme
    private void btnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            Uye uye = new Uye();

            uye.AdSoyad = txtAdSoyad.Text.Trim();
            uye.Bolum = txtBolum.Text.Trim();
            uye.Aktif = chkUyeAktif.Checked;

            servis.Ekle(uye);

            MessageBox.Show(
                "Üye başarıyla eklendi.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ListeyiYenile();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    // Üye güncelleme
    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Lütfen bir üye seçiniz.");
                return;
            }

            Uye uye = new Uye();

            uye.Id = secilenId;
            uye.AdSoyad = txtAdSoyad.Text.Trim();
            uye.Bolum = txtBolum.Text.Trim();
            uye.Aktif = chkUyeAktif.Checked;

            servis.Guncelle(uye);

            MessageBox.Show(
                "Üye başarıyla güncellendi.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ListeyiYenile();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    // Üye silme
    private void btnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Lütfen bir üye seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçilen üyeyi silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                servis.Sil(secilenId);

                MessageBox.Show("Üye başarıyla silindi.");

                ListeyiYenile();
            }
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Üye silinemedi. Bağlantıyı ve üyeye ait başvuruları kontrol edin.");
        }
    }

    // Temizle butonu
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        Temizle();

        txtAra.Clear();
        chkAktif.Checked = false;
    }

    // Aktif üye filtresi
    private void chkAktif_CheckedChanged(
        object? sender, EventArgs e)
    {
        Filtrele();
    }

    // Anlık üye arama
    private void txtAra_TextChanged(
        object? sender, EventArgs e)
    {
        Filtrele();
    }

    // Tablodan üye seçme
    private void tablo_CellClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        DataGridViewRow satir = tablo.Rows[e.RowIndex];

        secilenId = Convert.ToInt32(
            satir.Cells["Id"].Value);

        txtAdSoyad.Text =
            Convert.ToString(satir.Cells["AdSoyad"].Value);

        txtBolum.Text =
            Convert.ToString(satir.Cells["Bolum"].Value);

        chkUyeAktif.Checked =
            Convert.ToBoolean(satir.Cells["Aktif"].Value);
    }
}