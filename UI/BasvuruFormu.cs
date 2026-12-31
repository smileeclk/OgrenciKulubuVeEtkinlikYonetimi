using BLL;
using Model;

namespace UI;

public partial class BasvuruFormu : Form
{
    private BasvuruServisi servis = new BasvuruServisi();

    private UyeServisi uyeServisi = new UyeServisi();

    private EtkinlikServisi etkinlikServisi =
        new EtkinlikServisi();

    public BasvuruFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        try
        {
            // Üyeleri listeleme
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";
            cmbUye.DataSource = uyeServisi.Listele(false);
            cmbUye.SelectedIndex = -1;

            // Etkinlikleri listeleme
            cmbEtkinlik.DisplayMember = "Ad";
            cmbEtkinlik.ValueMember = "Id";
            cmbEtkinlik.DataSource = etkinlikServisi.Listele();
            cmbEtkinlik.SelectedIndex = -1;

            // Başvuruları listeleme
            tablo.DataSource = servis.Listele();
            tablo.Columns["Id"].DisplayIndex = 0;
            tablo.Columns["Id"].HeaderText = "ID";

            tablo.Columns["UyeId"].Visible = false;
            tablo.Columns["EtkinlikId"].Visible = false;

            tablo.Columns["UyeAdi"].HeaderText = "Üye Adı";

            tablo.Columns["EtkinlikAdi"].HeaderText =
                "Etkinlik Adı";

            tablo.Columns["BasvuruTarihi"].HeaderText =
                "Başvuru Tarihi";

            tablo.Columns["BasvuruTarihi"].DefaultCellStyle.Format =
                "dd.MM.yyyy HH:mm";

            tablo.Columns["Id"].FillWeight = 35;

            tablo.ClearSelection();

            lblSayi.Text =
                "Toplam Başvuru Sayısı: " + tablo.Rows.Count;
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Veriler yüklenemedi. VPN bağlantınızı kontrol edin.");
        }
    }

    private void btnBasvur_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbUye.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir üye seçiniz.");
                return;
            }

            if (cmbEtkinlik.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir etkinlik seçiniz.");
                return;
            }

            Uye uye = (Uye)cmbUye.SelectedItem;

            Etkinlik etkinlik =
                (Etkinlik)cmbEtkinlik.SelectedItem;

            servis.Ekle(uye, etkinlik);

            MessageBox.Show("Başvuru başarıyla oluşturuldu.");

            ListeyiYenile();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        try
        {
            if (tablo.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen iptal edilecek başvuruyu seçiniz.");

                return;
            }

            int id = Convert.ToInt32(
                tablo.SelectedRows[0].Cells["Id"].Value);

            DialogResult cevap = MessageBox.Show(
                "Başvuruyu iptal etmek istiyor musunuz?",
                "İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                servis.Iptal(id);

                MessageBox.Show("Başvuru iptal edildi.");

                ListeyiYenile();
            }
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message);
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        ListeyiYenile();
    }
}