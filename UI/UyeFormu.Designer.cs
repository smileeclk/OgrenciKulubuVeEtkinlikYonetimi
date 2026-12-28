namespace UI;

partial class UyeFormu
{
    private DataGridView tablo = new DataGridView();
    private CheckBox chkAktif = new CheckBox();
    private Label lblSayi = new Label();
    private Label baslik = new Label();

    private void InitializeComponent()
    {
        SuspendLayout();
        baslik.Text = "Kulüp üyeleri";
        baslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        baslik.ForeColor = Color.MidnightBlue;
        baslik.Location = new Point(20, 16);
        baslik.AutoSize = true;

        chkAktif.Text = "Sadece aktif üyeler";
        chkAktif.Location = new Point(24, 70);
        chkAktif.AutoSize = true;
        chkAktif.CheckedChanged += chkAktif_CheckedChanged;

        tablo.Location = new Point(24, 106);
        tablo.Size = new Size(612, 220);
        tablo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.RowHeadersVisible = false;
        tablo.BackgroundColor = Color.White;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        lblSayi.AutoSize = true;
        lblSayi.Location = new Point(24, 342);
        lblSayi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        Text = "G11 • Öğrenci Kulübü ve Etkinlik Yönetimi";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        MinimumSize = new Size(560, 360);
        ClientSize = new Size(660, 386);
        Controls.Add(baslik);
        Controls.Add(chkAktif);
        Controls.Add(tablo);
        Controls.Add(lblSayi);
        ResumeLayout(false);
        PerformLayout();
    }
}
