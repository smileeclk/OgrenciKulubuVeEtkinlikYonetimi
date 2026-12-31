using BLL;
using Model;
using System.Linq;

namespace UI;

public partial class EtkinlikFormu : Form
{
    private EtkinlikServisi servis = new EtkinlikServisi();

    private int secilenId = 0;

    private List<Etkinlik> tumEtkinlikler =
        new List<Etkinlik>();

    public EtkinlikFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    // Etkinlikleri veritabanından getirir
    private void ListeyiYenile()
    {
        try
        {
            tumEtkinlikler = servis.Listele();

            Filtrele();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Etkinlikler yüklenemedi. Bağlantınızı kontrol edin.");
        }
    }

    // Etkinlik arama ve filtreleme
    private void Filtrele()
    {
        string aranan = txtAra.Text.Trim();

        List<Etkinlik> sonuc = tumEtkinlikler
            .Where(e => !chkYaklasan.Checked ||
                        e.Tarih >= DateTime.Today)
            .Where(e => e.Ad.Contains(aranan,
                StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(e => e.Tarih)
            .ToList();

        tablo.DataSource = sonuc;

        tablo.Columns["Id"].DisplayIndex = 0;

        tablo.Columns["Id"].HeaderText = "ID";
        tablo.Columns["Ad"].HeaderText = "Etkinlik Adı";
        tablo.Columns["Tarih"].HeaderText = "Tarih ve Saat";
        tablo.Columns["Kontenjan"].HeaderText = "Kontenjan";

        tablo.Columns["Id"].FillWeight = 40;
        tablo.Columns["Ad"].FillWeight = 150;
        tablo.Columns["Tarih"].FillWeight = 120;
        tablo.Columns["Kontenjan"].FillWeight = 75;

        tablo.Columns["Tarih"].DefaultCellStyle.Format =
            "dd.MM.yyyy HH:mm";

        lblSayi.Text = "Etkinlik Sayısı: " + sonuc.Count;

        Temizle();
    }

    // Giriş alanlarını temizler
    private void Temizle()
    {
        txtAd.Clear();
        dtpTarih.Value = DateTime.Now;
        numKontenjan.Value = 10;

        secilenId = 0;

        tablo.ClearSelection();
    }

    // Etkinlik ekleme
    private void btnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            Etkinlik etkinlik = new Etkinlik();

            etkinlik.Ad = txtAd.Text.Trim();
            etkinlik.Tarih = dtpTarih.Value;
            etkinlik.Kontenjan = (int)numKontenjan.Value;

            servis.Ekle(etkinlik);

            MessageBox.Show(
                "Etkinlik başarıyla eklendi.",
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

    // Etkinlik güncelleme
    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Lütfen bir etkinlik seçiniz.");
                return;
            }

            Etkinlik etkinlik = new Etkinlik();

            etkinlik.Id = secilenId;
            etkinlik.Ad = txtAd.Text.Trim();
            etkinlik.Tarih = dtpTarih.Value;
            etkinlik.Kontenjan = (int)numKontenjan.Value;

            servis.Guncelle(etkinlik);

            MessageBox.Show(
                "Etkinlik başarıyla güncellendi.",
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

    // Etkinlik silme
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

    // Temizle butonu
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        Temizle();

        txtAra.Clear();
        chkYaklasan.Checked = false;
    }

    // Anlık etkinlik arama
    private void txtAra_TextChanged(
        object? sender, EventArgs e)
    {
        Filtrele();
    }

    // Yaklaşan etkinlik filtresi
    private void chkYaklasan_CheckedChanged(
        object? sender, EventArgs e)
    {
        Filtrele();
    }

    // Tablodan etkinlik seçme
    private void tablo_CellClick(object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        DataGridViewRow satir = tablo.Rows[e.RowIndex];

        secilenId = Convert.ToInt32(
            satir.Cells["Id"].Value);

        txtAd.Text = Convert.ToString(
            satir.Cells["Ad"].Value);

        dtpTarih.Value = Convert.ToDateTime(
            satir.Cells["Tarih"].Value);

        numKontenjan.Value = Convert.ToDecimal(
            satir.Cells["Kontenjan"].Value);
    }
}