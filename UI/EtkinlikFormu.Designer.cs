namespace UI;

partial class EtkinlikFormu
{
    private Label baslik = new Label();
    private Label lblAd = new Label();
    private Label lblTarih = new Label();
    private Label lblKontenjan = new Label();
    private Label lblSayi = new Label();

    private TextBox txtAd = new TextBox();

    private DateTimePicker dtpTarih = new DateTimePicker();

    private NumericUpDown numKontenjan = new NumericUpDown();

    private Button btnEkle = new Button();
    private Button btnGuncelle = new Button();
    private Button btnSil = new Button();
    private Button btnTemizle = new Button();

    private DataGridView tablo = new DataGridView();

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form ayarları
        Text = "G11 - Etkinlik Yönetimi";
        ClientSize = new Size(760, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Etkinlik Yönetimi";
        baslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        baslik.ForeColor = Color.MidnightBlue;
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Etkinlik adı
        lblAd.Text = "Etkinlik Adı";
        lblAd.Location = new Point(30, 75);
        lblAd.AutoSize = true;

        txtAd.Location = new Point(140, 72);
        txtAd.Size = new Size(270, 25);
        txtAd.MaxLength = 100;

        // Etkinlik tarihi
        lblTarih.Text = "Tarih ve Saat";
        lblTarih.Location = new Point(30, 115);
        lblTarih.AutoSize = true;

        dtpTarih.Location = new Point(140, 112);
        dtpTarih.Size = new Size(270, 25);
        dtpTarih.Format = DateTimePickerFormat.Custom;
        dtpTarih.CustomFormat = "dd.MM.yyyy HH:mm";

        // Kontenjan
        lblKontenjan.Text = "Kontenjan";
        lblKontenjan.Location = new Point(30, 155);
        lblKontenjan.AutoSize = true;

        numKontenjan.Location = new Point(140, 152);
        numKontenjan.Size = new Size(120, 25);
        numKontenjan.Minimum = 0;
        numKontenjan.Maximum = int.MaxValue;
        numKontenjan.Value = 10;

        // Ekle butonu
        btnEkle.Text = "Ekle";
        btnEkle.Location = new Point(30, 200);
        btnEkle.Size = new Size(110, 35);
        btnEkle.BackColor = Color.SeaGreen;
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat;
        btnEkle.Click += btnEkle_Click;

        // Güncelle butonu
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.Location = new Point(150, 200);
        btnGuncelle.Size = new Size(110, 35);
        btnGuncelle.BackColor = Color.SteelBlue;
        btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat;
        btnGuncelle.Click += btnGuncelle_Click;

        // Sil butonu
        btnSil.Text = "Sil";
        btnSil.Location = new Point(270, 200);
        btnSil.Size = new Size(110, 35);
        btnSil.BackColor = Color.Firebrick;
        btnSil.ForeColor = Color.White;
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.Click += btnSil_Click;

        // Temizle butonu
        btnTemizle.Text = "Temizle";
        btnTemizle.Location = new Point(390, 200);
        btnTemizle.Size = new Size(110, 35);
        btnTemizle.BackColor = Color.DimGray;
        btnTemizle.ForeColor = Color.White;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.Click += btnTemizle_Click;

        // Etkinlik tablosu
        tablo.Location = new Point(30, 260);
        tablo.Size = new Size(700, 255);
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

        // Etkinlik sayısı
        lblSayi.Location = new Point(30, 535);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(lblAd);
        Controls.Add(lblTarih);
        Controls.Add(lblKontenjan);
        Controls.Add(txtAd);
        Controls.Add(dtpTarih);
        Controls.Add(numKontenjan);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnSil);
        Controls.Add(btnTemizle);
        Controls.Add(tablo);
        Controls.Add(lblSayi);

        ResumeLayout(false);
        PerformLayout();
    }
}