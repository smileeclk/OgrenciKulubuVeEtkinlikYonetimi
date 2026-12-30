using BLL;
using Model;

namespace UI;

public partial class EtkinlikFormu : Form
{
    private EtkinlikServisi servis = new EtkinlikServisi();

    private int secilenId = 0;

    public EtkinlikFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        try
        {
            tablo.DataSource = servis.Listele();

            tablo.Columns["Ad"].HeaderText = "Etkinlik Adı";
            tablo.Columns["Tarih"].HeaderText = "Tarih ve Saat";

            tablo.Columns["Tarih"].DefaultCellStyle.Format =
                "dd.MM.yyyy HH:mm";

            lblSayi.Text = "Etkinlik Sayısı: " + tablo.Rows.Count;

            Temizle();
        }
        catch (Exception)
        {
            MessageBox.Show("Etkinlikler yüklenemedi. Bağlantınızı kontrol edin.");
        }
    }

    private void Temizle()
    {
        txtAd.Clear();
        dtpTarih.Value = DateTime.Now;
        numKontenjan.Value = 10;
        secilenId = 0;
        tablo.ClearSelection();
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            Etkinlik etkinlik = new Etkinlik();

            etkinlik.Ad = txtAd.Text.Trim();
            etkinlik.Tarih = dtpTarih.Value;
            etkinlik.Kontenjan = (int)numKontenjan.Value;

            servis.Ekle(etkinlik);

            MessageBox.Show("Etkinlik başarıyla eklendi.");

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
            Etkinlik etkinlik = new Etkinlik();

            etkinlik.Id = secilenId;
            etkinlik.Ad = txtAd.Text.Trim();
            etkinlik.Tarih = dtpTarih.Value;
            etkinlik.Kontenjan = (int)numKontenjan.Value;

            servis.Guncelle(etkinlik);

            MessageBox.Show("Etkinlik başarıyla güncellendi.");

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
                MessageBox.Show("Lütfen bir etkinlik seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçilen etkinliği silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                servis.Sil(secilenId);

                MessageBox.Show("Etkinlik başarıyla silindi.");

                ListeyiYenile();
            }
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        Temizle();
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

        txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);

        dtpTarih.Value =
            Convert.ToDateTime(satir.Cells["Tarih"].Value);

        numKontenjan.Value =
            Convert.ToDecimal(satir.Cells["Kontenjan"].Value);
    }
}