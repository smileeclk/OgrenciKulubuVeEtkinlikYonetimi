namespace UI;

partial class EtkinlikFormu
{
    private Panel bilgiPaneli = new Panel();

    private Label baslik = new Label();
    private Label lblAd = new Label();
    private Label lblTarih = new Label();
    private Label lblKontenjan = new Label();
    private Label lblSayi = new Label();
    private Label lblListe = new Label();

    private TextBox txtAd = new TextBox();
    private TextBox txtAra = new TextBox();

    private DateTimePicker dtpTarih = new DateTimePicker();
    private NumericUpDown numKontenjan = new NumericUpDown();

    private CheckBox chkYaklasan = new CheckBox();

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
        ClientSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Etkinlik Yönetimi";
        baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        baslik.ForeColor = Color.FromArgb(15, 35, 70);
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Etkinlik bilgileri paneli
        bilgiPaneli.Location = new Point(30, 75);
        bilgiPaneli.Size = new Size(840, 155);
        bilgiPaneli.BackColor = Color.White;
        bilgiPaneli.BorderStyle = BorderStyle.FixedSingle;

        // Etkinlik adı
        lblAd.Text = "Etkinlik Adı";
        lblAd.Location = new Point(20, 15);
        lblAd.Font = new Font("Segoe UI", 10);
        lblAd.AutoSize = true;

        txtAd.Location = new Point(20, 42);
        txtAd.Size = new Size(290, 30);
        txtAd.Font = new Font("Segoe UI", 10);
        txtAd.MaxLength = 100;
        txtAd.PlaceholderText = "Etkinlik adı giriniz";

        // Tarih ve saat
        lblTarih.Text = "Tarih ve Saat";
        lblTarih.Location = new Point(335, 15);
        lblTarih.Font = new Font("Segoe UI", 10);
        lblTarih.AutoSize = true;

        dtpTarih.Location = new Point(335, 42);
        dtpTarih.Size = new Size(250, 30);
        dtpTarih.Font = new Font("Segoe UI", 10);
        dtpTarih.Format = DateTimePickerFormat.Custom;
        dtpTarih.CustomFormat = "dd.MM.yyyy HH:mm";

        // Kontenjan
        lblKontenjan.Text = "Kontenjan";
        lblKontenjan.Location = new Point(610, 15);
        lblKontenjan.Font = new Font("Segoe UI", 10);
        lblKontenjan.AutoSize = true;

        numKontenjan.Location = new Point(610, 42);
        numKontenjan.Size = new Size(180, 30);
        numKontenjan.Font = new Font("Segoe UI", 10);
        numKontenjan.Minimum = 0;
        numKontenjan.Maximum = int.MaxValue;
        numKontenjan.Value = 10;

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
        bilgiPaneli.Controls.Add(lblAd);
        bilgiPaneli.Controls.Add(txtAd);
        bilgiPaneli.Controls.Add(lblTarih);
        bilgiPaneli.Controls.Add(dtpTarih);
        bilgiPaneli.Controls.Add(lblKontenjan);
        bilgiPaneli.Controls.Add(numKontenjan);
        bilgiPaneli.Controls.Add(btnEkle);
        bilgiPaneli.Controls.Add(btnGuncelle);
        bilgiPaneli.Controls.Add(btnSil);
        bilgiPaneli.Controls.Add(btnTemizle);

        // Liste başlığı
        lblListe.Text = "Etkinlik Listesi";
        lblListe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblListe.ForeColor = Color.FromArgb(15, 35, 70);
        lblListe.Location = new Point(25, 250);
        lblListe.AutoSize = true;

        // Arama kutusu
        txtAra.Location = new Point(30, 295);
        txtAra.Size = new Size(340, 30);
        txtAra.Font = new Font("Segoe UI", 10);
        txtAra.PlaceholderText = "Etkinlik adı ara...";
        txtAra.TextChanged += txtAra_TextChanged;

        // Yaklaşan etkinlik filtresi
        chkYaklasan.Text = "Sadece yaklaşan etkinlikler";
        chkYaklasan.Location = new Point(400, 297);
        chkYaklasan.Font = new Font("Segoe UI", 10);
        chkYaklasan.AutoSize = true;
        chkYaklasan.Cursor = Cursors.Hand;

        chkYaklasan.CheckedChanged +=
            chkYaklasan_CheckedChanged;

        // Etkinlik tablosu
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

        // Etkinlik sayısı
        lblSayi.Location = new Point(30, 575);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblSayi.ForeColor = Color.FromArgb(15, 35, 70);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(bilgiPaneli);
        Controls.Add(lblListe);
        Controls.Add(txtAra);
        Controls.Add(chkYaklasan);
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
        buton.Size = new Size(125, 38);

        buton.BackColor = renk;
        buton.ForeColor = Color.White;

        buton.Font = new Font("Segoe UI", 10);
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.Cursor = Cursors.Hand;
    }
}