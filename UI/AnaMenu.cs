using BLL;
using System.Linq;

namespace UI;

public partial class AnaMenu : Form
{
    private UyeServisi uyeServisi = new UyeServisi();
    private EtkinlikServisi etkinlikServisi = new EtkinlikServisi();
    private BasvuruServisi basvuruServisi = new BasvuruServisi();

    public AnaMenu()
    {
        InitializeComponent();

        Load += AnaMenu_Load;
        btnYenile.Click += btnYenile_Click;
    }

    private void AnaMenu_Load(object? sender, EventArgs e)
    {
        BilgileriGetir();
    }

    private void BilgileriGetir()
    {
        try
        {
            var uyeler = uyeServisi.Listele(false);
            var etkinlikler = etkinlikServisi.Listele();
            var basvurular = basvuruServisi.Listele();

            // Toplam sayılar
            lblUyeSayisi.Text = uyeler.Count.ToString();

            lblEtkinlikSayisi.Text =
                etkinlikler.Count.ToString();

            lblBasvuruSayisi.Text =
                basvurular.Count.ToString();

            // Bugün ve daha sonraki etkinlikler
            var yaklasanEtkinlikler = etkinlikler
                .Where(e => e.Tarih >= DateTime.Today)
                .OrderBy(e => e.Tarih)
                .ToList();

            tablo.DataSource = yaklasanEtkinlikler;

            tablo.ClearSelection();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                "Bilgiler yüklenemedi.\n" + hata.Message,
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        BilgileriGetir();
    }

    private void btnUyeler_Click(object? sender, EventArgs e)
    {
        using (UyeFormu form = new UyeFormu())
        {
            form.ShowDialog(this);
        }

        BilgileriGetir();
    }

    private void btnEtkinlikler_Click(object? sender, EventArgs e)
    {
        using (EtkinlikFormu form = new EtkinlikFormu())
        {
            form.ShowDialog(this);
        }

        BilgileriGetir();
    }

    private void btnBasvurular_Click(object? sender, EventArgs e)
    {
        using (BasvuruFormu form = new BasvuruFormu())
        {
            form.ShowDialog(this);
        }

        BilgileriGetir();
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        DialogResult cevap = MessageBox.Show(
            "Uygulamadan çıkmak istiyor musunuz?",
            "Çıkış Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (cevap == DialogResult.Yes)
        {
            Application.Exit();
        }
    }
}