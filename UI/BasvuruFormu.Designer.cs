namespace UI;

partial class BasvuruFormu
{
    private Label baslik = new Label();
    private Label lblUye = new Label();
    private Label lblEtkinlik = new Label();
    private Label lblSayi = new Label();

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
        ClientSize = new Size(760, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Başvuru Yönetimi";
        baslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        baslik.ForeColor = Color.MidnightBlue;
        baslik.Location = new Point(25, 15);
        baslik.AutoSize = true;

        // Üye seçimi
        lblUye.Text = "Üye Seç";
        lblUye.Location = new Point(30, 75);
        lblUye.AutoSize = true;

        cmbUye.Location = new Point(150, 72);
        cmbUye.Size = new Size(280, 25);
        cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;

        // Etkinlik seçimi
        lblEtkinlik.Text = "Etkinlik Seç";
        lblEtkinlik.Location = new Point(30, 115);
        lblEtkinlik.AutoSize = true;

        cmbEtkinlik.Location = new Point(150, 112);
        cmbEtkinlik.Size = new Size(280, 25);
        cmbEtkinlik.DropDownStyle = ComboBoxStyle.DropDownList;

        // Başvuru yap butonu
        btnBasvur.Text = "Başvuru Yap";
        btnBasvur.Location = new Point(30, 165);
        btnBasvur.Size = new Size(140, 35);
        btnBasvur.BackColor = Color.SeaGreen;
        btnBasvur.ForeColor = Color.White;
        btnBasvur.FlatStyle = FlatStyle.Flat;
        btnBasvur.Click += btnBasvur_Click;

        // Başvuru iptal butonu
        btnIptal.Text = "Başvuru İptal";
        btnIptal.Location = new Point(180, 165);
        btnIptal.Size = new Size(140, 35);
        btnIptal.BackColor = Color.Firebrick;
        btnIptal.ForeColor = Color.White;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Click += btnIptal_Click;

        // Yenile butonu
        btnYenile.Text = "Yenile";
        btnYenile.Location = new Point(330, 165);
        btnYenile.Size = new Size(110, 35);
        btnYenile.BackColor = Color.SteelBlue;
        btnYenile.ForeColor = Color.White;
        btnYenile.FlatStyle = FlatStyle.Flat;
        btnYenile.Click += btnYenile_Click;

        // Başvuru tablosu
        tablo.Location = new Point(30, 225);
        tablo.Size = new Size(700, 250);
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

        // Başvuru sayısı
        lblSayi.Location = new Point(30, 495);
        lblSayi.AutoSize = true;
        lblSayi.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(lblUye);
        Controls.Add(lblEtkinlik);
        Controls.Add(cmbUye);
        Controls.Add(cmbEtkinlik);
        Controls.Add(btnBasvur);
        Controls.Add(btnIptal);
        Controls.Add(btnYenile);
        Controls.Add(tablo);
        Controls.Add(lblSayi);

        ResumeLayout(false);
        PerformLayout();
    }
}