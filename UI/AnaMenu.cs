namespace UI;

public partial class AnaMenu : Form
{
    public AnaMenu()
    {
        InitializeComponent();
    }

    private void btnUyeler_Click(object? sender, EventArgs e)
    {
        using (UyeFormu form = new UyeFormu())
        {
            form.ShowDialog(this);
        }
    }

    private void btnEtkinlikler_Click(object? sender, EventArgs e)
    {
        using (EtkinlikFormu form = new EtkinlikFormu())
        {
            form.ShowDialog(this);
        }
    }

    private void btnBasvurular_Click(object? sender, EventArgs e)
    {
        using (BasvuruFormu form = new BasvuruFormu())
        {
            form.ShowDialog(this);
        }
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