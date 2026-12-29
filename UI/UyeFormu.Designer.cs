namespace UI;

partial class UyeFormu
{
    private DataGridView tablo = new DataGridView();

    private Label baslik = new Label();
    private Label lblAdSoyad = new Label();
    private Label lblBolum = new Label();
    private Label lblSayi = new Label();

    private TextBox txtAdSoyad = new TextBox();
    private TextBox txtBolum = new TextBox();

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
        Text = "G11 - Öğrenci Kulübü ve Etkinlik Yönetimi";
        ClientSize = new Size(760, 550);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Kulüp Üyeleri";
        baslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        baslik.ForeColor = Color.MidnightBlue;
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Ad soyad
        lblAdSoyad.Text = "Ad Soyad";
        lblAdSoyad.Location = new Point(30, 75);
        lblAdSoyad.AutoSize = true;

        txtAdSoyad.Location = new Point(120, 72);
        txtAdSoyad.Size = new Size(240, 25);
        txtAdSoyad.MaxLength = 100;

        // Bölüm
        lblBolum.Text = "Bölüm";
        lblBolum.Location = new Point(30, 115);
        lblBolum.AutoSize = true;

        txtBolum.Location = new Point(120, 112);
        txtBolum.Size = new Size(240, 25);
        txtBolum.MaxLength = 100;

        // Üyenin aktiflik durumu
        chkUyeAktif.Text = "Aktif Üye";
        chkUyeAktif.Location = new Point(390, 75);
        chkUyeAktif.AutoSize = true;
        chkUyeAktif.Checked = true;

        // Ekle butonu
        btnEkle.Text = "Ekle";
        btnEkle.Location = new Point(30, 160);
        btnEkle.Size = new Size(110, 35);
        btnEkle.BackColor = Color.SeaGreen;
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat;
        btnEkle.Click += btnEkle_Click;

        // Güncelle butonu
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.Location = new Point(150, 160);
        btnGuncelle.Size = new Size(110, 35);
        btnGuncelle.BackColor = Color.SteelBlue;
        btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat;
        btnGuncelle.Click += btnGuncelle_Click;

        // Sil butonu
        btnSil.Text = "Sil";
        btnSil.Location = new Point(270, 160);
        btnSil.Size = new Size(110, 35);
        btnSil.BackColor = Color.Firebrick;
        btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.Click += btnSil_Click;

        // Temizle butonu
        btnTemizle.Text = "Temizle";
        btnTemizle.Location = new Point(390, 160);
        btnTemizle.Size = new Size(110, 35);
        btnTemizle.BackColor = Color.DimGray;
        btnTemizle.ForeColor = Color.White;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.Click += btnTemizle_Click;

        // Aktif üye filtresi
        chkAktif.Text = "Sadece aktif üyeler";
        chkAktif.Location = new Point(30, 215);
        chkAktif.AutoSize = true;
        chkAktif.CheckedChanged += chkAktif_CheckedChanged;

        // Üye tablosu
        tablo.Location = new Point(30, 250);
        tablo.Size = new Size(700, 240);
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;
        tablo.BackgroundColor = Color.White;
        tablo.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        tablo.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        tablo.CellClick += tablo_CellClick;

        // Üye sayısı
        lblSayi.Location = new Point(30, 505);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(lblAdSoyad);
        Controls.Add(lblBolum);
        Controls.Add(txtAdSoyad);
        Controls.Add(txtBolum);
        Controls.Add(chkUyeAktif);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnSil);
        Controls.Add(btnTemizle);
        Controls.Add(chkAktif);
        Controls.Add(tablo);
        Controls.Add(lblSayi);

        ResumeLayout(false);
        PerformLayout();
    }
}