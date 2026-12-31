namespace UI;

partial class AnaMenu
{
    private Panel solMenu = new Panel();

    private Label baslik = new Label();
    private Label menuBaslik = new Label();
    private Label etkinlikBaslik = new Label();
    private Label anaSayfa = new Label();

    private Label lblUyeSayisi = new Label();
    private Label lblEtkinlikSayisi = new Label();
    private Label lblBasvuruSayisi = new Label();

    private Button btnUyeler = new Button();
    private Button btnEtkinlikler = new Button();
    private Button btnBasvurular = new Button();
    private Button btnCikis = new Button();
    private Button btnYenile = new Button();

    private DataGridView tablo = new DataGridView();

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form ayarları
        Text = "G11 - Öğrenci Kulübü ve Etkinlik Yönetimi";
        ClientSize = new Size(1000, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Sol menü
        solMenu.BackColor = Color.FromArgb(15, 35, 70);
        solMenu.Location = new Point(0, 0);
        solMenu.Size = new Size(220, 620);

        // Menü başlığı
        menuBaslik.Text = "Kulüp Yönetimi";
        menuBaslik.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        menuBaslik.ForeColor = Color.White;
        menuBaslik.Location = new Point(0, 25);
        menuBaslik.Size = new Size(220, 45);
        menuBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // Aktif sayfa
        anaSayfa.Text = "Ana Sayfa";
        anaSayfa.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        anaSayfa.ForeColor = Color.White;
        anaSayfa.BackColor = Color.FromArgb(52, 120, 210);
        anaSayfa.Location = new Point(0, 105);
        anaSayfa.Size = new Size(220, 50);
        anaSayfa.Padding = new Padding(20, 0, 0, 0);
        anaSayfa.TextAlign = ContentAlignment.MiddleLeft;

        // Menü butonları
        MenuButonuAyarla(btnUyeler, "Üyeler", 160);
        MenuButonuAyarla(btnEtkinlikler, "Etkinlikler", 215);
        MenuButonuAyarla(btnBasvurular, "Başvurular", 270);
        MenuButonuAyarla(btnCikis, "Çıkış", 550);

        btnUyeler.Click += btnUyeler_Click;
        btnEtkinlikler.Click += btnEtkinlikler_Click;
        btnBasvurular.Click += btnBasvurular_Click;
        btnCikis.Click += btnCikis_Click;

        solMenu.Controls.Add(menuBaslik);
        solMenu.Controls.Add(anaSayfa);
        solMenu.Controls.Add(btnUyeler);
        solMenu.Controls.Add(btnEtkinlikler);
        solMenu.Controls.Add(btnBasvurular);
        solMenu.Controls.Add(btnCikis);

        // Ana sayfa başlığı
        baslik.Text = "Ana Sayfa";
        baslik.Font = new Font("Segoe UI", 23, FontStyle.Bold);
        baslik.ForeColor = Color.FromArgb(15, 35, 70);
        baslik.Location = new Point(245, 25);
        baslik.AutoSize = true;

        // İstatistik kutuları
        Panel uyePanel = KartOlustur(
            "Üye Sayısı", lblUyeSayisi, 250);

        Panel etkinlikPanel = KartOlustur(
            "Etkinlik Sayısı", lblEtkinlikSayisi, 495);

        Panel basvuruPanel = KartOlustur(
            "Başvuru Sayısı", lblBasvuruSayisi, 740);

        // Yaklaşan etkinlikler başlığı
        etkinlikBaslik.Text = "Yaklaşan Etkinlikler";
        etkinlikBaslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        etkinlikBaslik.ForeColor = Color.FromArgb(15, 35, 70);
        etkinlikBaslik.Location = new Point(245, 260);
        etkinlikBaslik.AutoSize = true;

        // Etkinlik tablosu
        tablo.Location = new Point(250, 310);
        tablo.Size = new Size(720, 225);
        tablo.BackgroundColor = Color.White;
        tablo.BorderStyle = BorderStyle.FixedSingle;

        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.AllowUserToResizeRows = false;
        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;

        tablo.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        tablo.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        tablo.AutoGenerateColumns = false;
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

        // Tablo sütunları
        tablo.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Ad",
            HeaderText = "Etkinlik Adı",
            DataPropertyName = "Ad",
            FillWeight = 150
        });

        tablo.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Tarih",
            HeaderText = "Tarih",
            DataPropertyName = "Tarih",
            FillWeight = 100,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd.MM.yyyy"
            }
        });

        tablo.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Kontenjan",
            HeaderText = "Kontenjan",
            DataPropertyName = "Kontenjan",
            FillWeight = 80
        });

        // Yenile butonu
        btnYenile.Text = "Yenile";
        btnYenile.Location = new Point(850, 553);
        btnYenile.Size = new Size(120, 40);
        btnYenile.Font = new Font("Segoe UI", 10);

        btnYenile.BackColor = Color.FromArgb(52, 120, 210);
        btnYenile.ForeColor = Color.White;
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.Cursor = Cursors.Hand;

        // Kontrolleri forma ekleme
        Controls.Add(solMenu);
        Controls.Add(baslik);
        Controls.Add(uyePanel);
        Controls.Add(etkinlikPanel);
        Controls.Add(basvuruPanel);
        Controls.Add(etkinlikBaslik);
        Controls.Add(tablo);
        Controls.Add(btnYenile);

        ResumeLayout(false);
        PerformLayout();
    }

    // Sol menü butonlarının ortak tasarımı
    private void MenuButonuAyarla(
        Button buton, string yazi, int y)
    {
        buton.Text = yazi;
        buton.Location = new Point(0, y);
        buton.Size = new Size(220, 50);

        buton.BackColor = Color.FromArgb(15, 35, 70);
        buton.ForeColor = Color.White;

        buton.Font = new Font("Segoe UI", 12);
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;

        buton.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(35, 65, 110);

        buton.TextAlign = ContentAlignment.MiddleLeft;
        buton.Padding = new Padding(20, 0, 0, 0);
        buton.Cursor = Cursors.Hand;
    }

    // İstatistik kutularının ortak tasarımı
    private Panel KartOlustur(
        string yazi, Label sayi, int x)
    {
        Panel kart = new Panel();

        kart.Location = new Point(x, 100);
        kart.Size = new Size(230, 130);
        kart.BackColor = Color.White;
        kart.BorderStyle = BorderStyle.FixedSingle;

        Label kartBaslik = new Label();

        kartBaslik.Text = yazi;
        kartBaslik.Font = new Font("Segoe UI", 11);
        kartBaslik.ForeColor = Color.FromArgb(50, 50, 50);
        kartBaslik.Location = new Point(15, 12);
        kartBaslik.AutoSize = true;

        sayi.Text = "0";
        sayi.Font = new Font("Segoe UI", 27, FontStyle.Bold);
        sayi.ForeColor = Color.FromArgb(15, 35, 70);
        sayi.Location = new Point(0, 45);
        sayi.Size = new Size(228, 65);
        sayi.TextAlign = ContentAlignment.MiddleCenter;

        kart.Controls.Add(kartBaslik);
        kart.Controls.Add(sayi);

        return kart;
    }
}