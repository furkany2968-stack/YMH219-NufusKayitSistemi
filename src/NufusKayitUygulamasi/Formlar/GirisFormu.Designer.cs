namespace NufusKayitUygulamasi.Formlar;

partial class GirisFormu
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
        lblKullanici = new DevExpress.XtraEditors.LabelControl();
        txtKullanici = new DevExpress.XtraEditors.TextEdit();
        lblSifre = new DevExpress.XtraEditors.LabelControl();
        txtSifre = new DevExpress.XtraEditors.TextEdit();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        btnCikis = new DevExpress.XtraEditors.SimpleButton();
        lblHata = new DevExpress.XtraEditors.LabelControl();
        lblDemo = new DevExpress.XtraEditors.LabelControl();
        lblSunucu = new DevExpress.XtraEditors.LabelControl();
        btnSunucu = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new Point(28, 22);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Nüfus Kayıt Sistemi";
        //
        // lblAltBaslik
        //
        lblAltBaslik.Appearance.ForeColor = Color.Gray;
        lblAltBaslik.Appearance.Options.UseForeColor = true;
        lblAltBaslik.Location = new Point(30, 58);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Text = "Eğitim amaçlı demo uygulama — tüm veriler sahtedir";
        //
        // lblKullanici
        //
        lblKullanici.Location = new Point(30, 100);
        lblKullanici.Name = "lblKullanici";
        lblKullanici.Text = "Kullanıcı adı";
        //
        // txtKullanici
        //
        txtKullanici.Location = new Point(130, 96);
        txtKullanici.Name = "txtKullanici";
        txtKullanici.Properties.MaxLength = 20;
        txtKullanici.Size = new Size(230, 26);
        txtKullanici.TabIndex = 0;
        //
        // lblSifre
        //
        lblSifre.Location = new Point(30, 140);
        lblSifre.Name = "lblSifre";
        lblSifre.Text = "Şifre";
        //
        // txtSifre
        //
        txtSifre.Location = new Point(130, 136);
        txtSifre.Name = "txtSifre";
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.MaxLength = 50;
        txtSifre.Size = new Size(230, 26);
        txtSifre.TabIndex = 1;
        //
        // lblHata
        //
        lblHata.Appearance.ForeColor = Color.Firebrick;
        lblHata.Appearance.Options.UseForeColor = true;
        lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblHata.Location = new Point(30, 172);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(330, 20);
        //
        // btnGiris
        //
        btnGiris.Location = new Point(170, 200);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(92, 32);
        btnGiris.TabIndex = 2;
        btnGiris.Text = "Giriş";
        btnGiris.Click += btnGiris_Click;
        //
        // btnCikis
        //
        btnCikis.Location = new Point(268, 200);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new Size(92, 32);
        btnCikis.TabIndex = 3;
        btnCikis.Text = "Çıkış";
        btnCikis.Click += btnCikis_Click;
        //
        // lblDemo
        //
        lblDemo.Appearance.ForeColor = Color.DimGray;
        lblDemo.Appearance.Options.UseForeColor = true;
        lblDemo.Location = new Point(30, 252);
        lblDemo.Name = "lblDemo";
        lblDemo.Text = "Demo hesaplar:  memur / Memur2026!    mudur / Mudur2026!";
        //
        // lblSunucu
        //
        lblSunucu.Appearance.ForeColor = Color.DimGray;
        lblSunucu.Appearance.Options.UseForeColor = true;
        lblSunucu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblSunucu.Location = new Point(30, 288);
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Size = new Size(200, 20);
        //
        // btnSunucu
        //
        btnSunucu.Location = new Point(238, 282);
        btnSunucu.Name = "btnSunucu";
        btnSunucu.Size = new Size(122, 30);
        btnSunucu.TabIndex = 4;
        btnSunucu.Text = "Sunucu Ayarları";
        btnSunucu.Click += btnSunucu_Click;
        //
        // GirisFormu
        //
        AcceptButton = btnGiris;
        CancelButton = btnCikis;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(392, 330);
        Controls.Add(lblBaslik);
        Controls.Add(lblAltBaslik);
        Controls.Add(lblKullanici);
        Controls.Add(txtKullanici);
        Controls.Add(lblSifre);
        Controls.Add(txtSifre);
        Controls.Add(lblHata);
        Controls.Add(btnGiris);
        Controls.Add(btnCikis);
        Controls.Add(lblDemo);
        Controls.Add(lblSunucu);
        Controls.Add(btnSunucu);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GirisFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Giriş — Nüfus Kayıt Sistemi (Demo)";
        ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblAltBaslik;
    private DevExpress.XtraEditors.LabelControl lblKullanici;
    private DevExpress.XtraEditors.TextEdit txtKullanici;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private DevExpress.XtraEditors.SimpleButton btnGiris;
    private DevExpress.XtraEditors.SimpleButton btnCikis;
    private DevExpress.XtraEditors.LabelControl lblHata;
    private DevExpress.XtraEditors.LabelControl lblDemo;
    private DevExpress.XtraEditors.LabelControl lblSunucu;
    private DevExpress.XtraEditors.SimpleButton btnSunucu;
}
