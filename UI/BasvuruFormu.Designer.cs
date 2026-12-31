namespace UI;

partial class BasvuruFormu
{
    private Panel bilgiPaneli = new Panel();

    private Label baslik = new Label();
    private Label lblUye = new Label();
    private Label lblEtkinlik = new Label();
    private Label lblSayi = new Label();
    private Label lblListe = new Label();

    private ComboBox cmbUye = new ComboBox();
    private ComboBox cmbEtkinlik = new ComboBox();

    private Button btnBasvur = new Button();
    private Button btnIptal = new Button();
    private Button btnYenile = new Button();

    private DataGridView tablo = new DataGridView();

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form ayarları
        Text = "G11 - Başvuru Yönetimi";
        ClientSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Başvuru Yönetimi";
        baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        baslik.ForeColor = Color.FromArgb(15, 35, 70);
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Başvuru bilgileri paneli
        bilgiPaneli.Location = new Point(30, 75);
        bilgiPaneli.Size = new Size(840, 155);
        bilgiPaneli.BackColor = Color.White;
        bilgiPaneli.BorderStyle = BorderStyle.FixedSingle;

        // Üye seçimi
        lblUye.Text = "Üye Seç";
        lblUye.Location = new Point(20, 15);
        lblUye.Font = new Font("Segoe UI", 10);
        lblUye.AutoSize = true;

        cmbUye.Location = new Point(20, 42);
        cmbUye.Size = new Size(380, 30);
        cmbUye.Font = new Font("Segoe UI", 10);
        cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;

        // Etkinlik seçimi
        lblEtkinlik.Text = "Etkinlik Seç";
        lblEtkinlik.Location = new Point(430, 15);
        lblEtkinlik.Font = new Font("Segoe UI", 10);
        lblEtkinlik.AutoSize = true;

        cmbEtkinlik.Location = new Point(430, 42);
        cmbEtkinlik.Size = new Size(380, 30);
        cmbEtkinlik.Font = new Font("Segoe UI", 10);
        cmbEtkinlik.DropDownStyle = ComboBoxStyle.DropDownList;

        // İşlem butonları
        ButonAyarla(btnBasvur, "Başvuru Yap", 20,
            Color.FromArgb(35, 145, 95));

        ButonAyarla(btnIptal, "Başvuru İptal", 190,
            Color.FromArgb(195, 55, 55));

        ButonAyarla(btnYenile, "Yenile", 360,
            Color.FromArgb(52, 120, 210));

        btnBasvur.Click += btnBasvur_Click;
        btnIptal.Click += btnIptal_Click;
        btnYenile.Click += btnYenile_Click;

        // Panel içerikleri
        bilgiPaneli.Controls.Add(lblUye);
        bilgiPaneli.Controls.Add(cmbUye);
        bilgiPaneli.Controls.Add(lblEtkinlik);
        bilgiPaneli.Controls.Add(cmbEtkinlik);
        bilgiPaneli.Controls.Add(btnBasvur);
        bilgiPaneli.Controls.Add(btnIptal);
        bilgiPaneli.Controls.Add(btnYenile);

        // Liste başlığı
        lblListe.Text = "Başvuru Listesi";
        lblListe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblListe.ForeColor = Color.FromArgb(15, 35, 70);
        lblListe.Location = new Point(25, 250);
        lblListe.AutoSize = true;

        // Başvuru tablosu
        tablo.Location = new Point(30, 300);
        tablo.Size = new Size(840, 260);

        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.AllowUserToResizeRows = false;

        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;
        tablo.BackgroundColor = Color.White;
        tablo.BorderStyle = BorderStyle.FixedSingle;

        tablo.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tablo.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        tablo.EnableHeadersVisualStyles = false;

        tablo.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(225, 232, 242);

        tablo.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.FromArgb(15, 35, 70);

        tablo.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);

        tablo.ColumnHeadersHeight = 38;
        tablo.RowTemplate.Height = 32;

        tablo.DefaultCellStyle.Font =
            new Font("Segoe UI", 10);

        tablo.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(52, 120, 210);

        tablo.DefaultCellStyle.SelectionForeColor =
            Color.White;

        tablo.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(242, 246, 252);

        tablo.GridColor = Color.LightGray;

        // Başvuru sayısı
        lblSayi.Location = new Point(30, 575);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblSayi.ForeColor = Color.FromArgb(15, 35, 70);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(bilgiPaneli);
        Controls.Add(lblListe);
        Controls.Add(tablo);
        Controls.Add(lblSayi);

        ResumeLayout(false);
        PerformLayout();
    }

    // Butonların ortak tasarımı
    private void ButonAyarla(
        Button buton, string yazi, int x, Color renk)
    {
        buton.Text = yazi;
        buton.Location = new Point(x, 95);
        buton.Size = new Size(155, 38);

        buton.BackColor = renk;
        buton.ForeColor = Color.White;

        buton.Font = new Font("Segoe UI", 10);
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.Cursor = Cursors.Hand;
    }
}