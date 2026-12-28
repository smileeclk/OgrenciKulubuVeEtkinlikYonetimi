using BLL;

namespace UI;

public partial class UyeFormu : Form
{
    private UyeServisi servis = new UyeServisi();

    public UyeFormu()
    {
        InitializeComponent();
        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        tablo.DataSource = servis.Listele(chkAktif.Checked);
        tablo.Columns["AdSoyad"].HeaderText = "Ad soyad";
        tablo.Columns["Bolum"].HeaderText = "Bölüm";
        lblSayi.Text = "Üye sayısı " + tablo.Rows.Count;
    }

    private void chkAktif_CheckedChanged(object? sender, EventArgs e)
    {
        ListeyiYenile();
    }
}
