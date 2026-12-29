using BLL;
using Model;

namespace UI;

public partial class UyeFormu : Form
{
    private UyeServisi servis = new UyeServisi();

    private int secilenId = 0;

    public UyeFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        try
        {
            tablo.DataSource = servis.Listele(chkAktif.Checked);

            tablo.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            tablo.Columns["Bolum"].HeaderText = "Bölüm";

            lblSayi.Text = "Üye Sayısı: " + tablo.Rows.Count;

            Temizle();
        }
        catch (Exception)
        {
            MessageBox.Show("Liste yüklenemedi. VPN bağlantınızı kontrol edin.");
        }
    }

    private void Temizle()
    {
        txtAdSoyad.Clear();
        txtBolum.Clear();
        chkUyeAktif.Checked = true;
        secilenId = 0;
        tablo.ClearSelection();
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            Uye uye = new Uye();

            uye.AdSoyad = txtAdSoyad.Text.Trim();
            uye.Bolum = txtBolum.Text.Trim();
            uye.Aktif = chkUyeAktif.Checked;

            servis.Ekle(uye);

            MessageBox.Show("Üye başarıyla eklendi.");

            ListeyiYenile();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            Uye uye = new Uye();

            uye.Id = secilenId;
            uye.AdSoyad = txtAdSoyad.Text.Trim();
            uye.Bolum = txtBolum.Text.Trim();
            uye.Aktif = chkUyeAktif.Checked;

            servis.Guncelle(uye);

            MessageBox.Show("Üye başarıyla güncellendi.");

            ListeyiYenile();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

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

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        Temizle();
    }

    private void chkAktif_CheckedChanged(object? sender, EventArgs e)
    {
        ListeyiYenile();
    }

    private void tablo_CellClick(object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        DataGridViewRow satir = tablo.Rows[e.RowIndex];

        secilenId = Convert.ToInt32(satir.Cells["Id"].Value);

        txtAdSoyad.Text =
            Convert.ToString(satir.Cells["AdSoyad"].Value);

        txtBolum.Text =
            Convert.ToString(satir.Cells["Bolum"].Value);

        chkUyeAktif.Checked =
            Convert.ToBoolean(satir.Cells["Aktif"].Value);
    }
}