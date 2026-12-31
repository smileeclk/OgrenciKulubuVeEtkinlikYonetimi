namespace UI;

partial class UyeFormu
{
    private DataGridView tablo = new DataGridView();

    private Panel bilgiPaneli = new Panel();

    private Label baslik = new Label();
    private Label lblAdSoyad = new Label();
    private Label lblBolum = new Label();
    private Label lblSayi = new Label();
    private Label lblListe = new Label();

    private TextBox txtAdSoyad = new TextBox();
    private TextBox txtBolum = new TextBox();
    private TextBox txtAra = new TextBox();

    private CheckBox chkAktif = new CheckBox();
    private CheckBox chkUyeAktif = new CheckBox();

    private Button btnEkle = new Button();
    private Button btnGuncelle = new Button();
    private Button btnSil = new Button();
    private Button btnTemizle = new Button();

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form ayarları
        Text = "G11 - Üye Yönetimi";
        ClientSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Üye Yönetimi";
        baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        baslik.ForeColor = Color.FromArgb(15, 35, 70);
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Üye bilgileri paneli
        bilgiPaneli.Location = new Point(30, 75);
        bilgiPaneli.Size = new Size(840, 155);
        bilgiPaneli.BackColor = Color.White;
        bilgiPaneli.BorderStyle = BorderStyle.FixedSingle;

        // Ad soyad
        lblAdSoyad.Text = "Ad Soyad";
        lblAdSoyad.Location = new Point(20, 15);
        lblAdSoyad.Font = new Font("Segoe UI", 10);
        lblAdSoyad.AutoSize = true;

        txtAdSoyad.Location = new Point(20, 42);
        txtAdSoyad.Size = new Size(280, 30);
        txtAdSoyad.Font = new Font("Segoe UI", 10);
        txtAdSoyad.MaxLength = 100;
        txtAdSoyad.PlaceholderText = "Ad soyad giriniz";

        // Bölüm
        lblBolum.Text = "Bölüm";
        lblBolum.Location = new Point(325, 15);
        lblBolum.Font = new Font("Segoe UI", 10);
        lblBolum.AutoSize = true;

        txtBolum.Location = new Point(325, 42);
        txtBolum.Size = new Size(280, 30);
        txtBolum.Font = new Font("Segoe UI", 10);
        txtBolum.MaxLength = 100;
        txtBolum.PlaceholderText = "Bölüm giriniz";

        // Aktiflik durumu
        chkUyeAktif.Text = "Aktif Üye";
        chkUyeAktif.Location = new Point(640, 44);
        chkUyeAktif.Font = new Font("Segoe UI", 10);
        chkUyeAktif.AutoSize = true;
        chkUyeAktif.Checked = true;
        chkUyeAktif.Cursor = Cursors.Hand;

        // İşlem butonları
        ButonAyarla(btnEkle, "Ekle", 20,
            Color.FromArgb(35, 145, 95));

        ButonAyarla(btnGuncelle, "Güncelle", 160,
            Color.FromArgb(52, 120, 210));

        ButonAyarla(btnSil, "Sil", 300,
            Color.FromArgb(195, 55, 55));

        ButonAyarla(btnTemizle, "Temizle", 440,
            Color.FromArgb(100, 110, 125));

        btnEkle.Click += btnEkle_Click;
        btnGuncelle.Click += btnGuncelle_Click;
        btnSil.Click += btnSil_Click;
        btnTemizle.Click += btnTemizle_Click;

        // Panel içerikleri
        bilgiPaneli.Controls.Add(lblAdSoyad);
        bilgiPaneli.Controls.Add(txtAdSoyad);
        bilgiPaneli.Controls.Add(lblBolum);
        bilgiPaneli.Controls.Add(txtBolum);
        bilgiPaneli.Controls.Add(chkUyeAktif);
        bilgiPaneli.Controls.Add(btnEkle);
        bilgiPaneli.Controls.Add(btnGuncelle);
        bilgiPaneli.Controls.Add(btnSil);
        bilgiPaneli.Controls.Add(btnTemizle);

        // Liste başlığı
        lblListe.Text = "Üye Listesi";
        lblListe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblListe.ForeColor = Color.FromArgb(15, 35, 70);
        lblListe.Location = new Point(25, 250);
        lblListe.AutoSize = true;

        // Arama kutusu
        txtAra.Location = new Point(30, 295);
        txtAra.Size = new Size(340, 30);
        txtAra.Font = new Font("Segoe UI", 10);
        txtAra.PlaceholderText = "Ad soyad veya bölüm ara...";
        txtAra.TextChanged += txtAra_TextChanged;

        // Aktif üye filtresi
        chkAktif.Text = "Sadece aktif üyeler";
        chkAktif.Location = new Point(400, 297);
        chkAktif.Font = new Font("Segoe UI", 10);
        chkAktif.AutoSize = true;
        chkAktif.Cursor = Cursors.Hand;
        chkAktif.CheckedChanged += chkAktif_CheckedChanged;

        // Üye tablosu
        tablo.Location = new Point(30, 340);
        tablo.Size = new Size(840, 220);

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
        tablo.CellClick += tablo_CellClick;

        // Üye sayısı
        lblSayi.Location = new Point(30, 575);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblSayi.ForeColor = Color.FromArgb(15, 35, 70);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(bilgiPaneli);
        Controls.Add(lblListe);
        Controls.Add(txtAra);
        Controls.Add(chkAktif);
        Controls.Add(tablo);
        Controls.Add(lblSayi);

        ResumeLayout(false);
        PerformLayout();
    }

    // Butonların ortak özellikleri
    private void ButonAyarla(
        Button buton, string yazi, int x, Color renk)
    {
        buton.Text = yazi;
        buton.Location = new Point(x, 95);
        buton.Size = new Size(125, 38);

        buton.BackColor = renk;
        buton.ForeColor = Color.White;

        buton.Font = new Font("Segoe UI", 10);
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.Cursor = Cursors.Hand;
    }
}