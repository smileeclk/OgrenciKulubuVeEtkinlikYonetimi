namespace UI;

partial class AnaMenu
{
    private Label baslik = new Label();
    private Label altBaslik = new Label();

    private Button btnUyeler = new Button();
    private Button btnEtkinlikler = new Button();
    private Button btnBasvurular = new Button();
    private Button btnCikis = new Button();

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form ayarları
        Text = "G11 - Öğrenci Kulübü ve Etkinlik Yönetimi";
        ClientSize = new Size(550, 470);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Başlık
        baslik.Text = "Öğrenci Kulübü ve Etkinlik Yönetimi";
        baslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
        baslik.ForeColor = Color.MidnightBlue;
        baslik.Location = new Point(0, 35);
        baslik.Size = new Size(550, 50);
        baslik.TextAlign = ContentAlignment.MiddleCenter;

        // Alt başlık
        altBaslik.Text = "Ana Menü";
        altBaslik.Font = new Font("Segoe UI", 12);
        altBaslik.ForeColor = Color.DimGray;
        altBaslik.Location = new Point(0, 85);
        altBaslik.Size = new Size(550, 30);
        altBaslik.TextAlign = ContentAlignment.MiddleCenter;

        // Üye yönetimi
        btnUyeler.Text = "Üye Yönetimi";
        btnUyeler.Location = new Point(125, 140);
        btnUyeler.Size = new Size(300, 50);
        btnUyeler.BackColor = Color.SteelBlue;
        btnUyeler.ForeColor = Color.White;
        btnUyeler.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnUyeler.FlatStyle = FlatStyle.Flat;
        btnUyeler.Cursor = Cursors.Hand;
        btnUyeler.Click += btnUyeler_Click;

        // Etkinlik yönetimi
        btnEtkinlikler.Text = "Etkinlik Yönetimi";
        btnEtkinlikler.Location = new Point(125, 205);
        btnEtkinlikler.Size = new Size(300, 50);
        btnEtkinlikler.BackColor = Color.SeaGreen;
        btnEtkinlikler.ForeColor = Color.White;
        btnEtkinlikler.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnEtkinlikler.FlatStyle = FlatStyle.Flat;
        btnEtkinlikler.Cursor = Cursors.Hand;
        btnEtkinlikler.Click += btnEtkinlikler_Click;

        // Başvuru yönetimi
        btnBasvurular.Text = "Başvuru Yönetimi";
        btnBasvurular.Location = new Point(125, 270);
        btnBasvurular.Size = new Size(300, 50);
        btnBasvurular.BackColor = Color.DarkSlateBlue;
        btnBasvurular.ForeColor = Color.White;
        btnBasvurular.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnBasvurular.FlatStyle = FlatStyle.Flat;
        btnBasvurular.Cursor = Cursors.Hand;
        btnBasvurular.Click += btnBasvurular_Click;

        // Çıkış
        btnCikis.Text = "Çıkış";
        btnCikis.Location = new Point(125, 335);
        btnCikis.Size = new Size(300, 50);
        btnCikis.BackColor = Color.Firebrick;
        btnCikis.ForeColor = Color.White;
        btnCikis.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnCikis.FlatStyle = FlatStyle.Flat;
        btnCikis.Cursor = Cursors.Hand;
        btnCikis.Click += btnCikis_Click;

        // Kontrolleri forma ekleme
        Controls.Add(baslik);
        Controls.Add(altBaslik);
        Controls.Add(btnUyeler);
        Controls.Add(btnEtkinlikler);
        Controls.Add(btnBasvurular);
        Controls.Add(btnCikis);

        ResumeLayout(false);
    }
}