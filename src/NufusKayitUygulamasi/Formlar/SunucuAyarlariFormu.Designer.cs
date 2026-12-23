namespace NufusKayitUygulamasi.Formlar;

partial class SunucuAyarlariFormu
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
        lblHata = new DevExpress.XtraEditors.LabelControl();
        lblSunucu = new DevExpress.XtraEditors.LabelControl();
        txtSunucu = new DevExpress.XtraEditors.TextEdit();
        lblVeritabani = new DevExpress.XtraEditors.LabelControl();
        txtVeritabani = new DevExpress.XtraEditors.TextEdit();
        lblIpucu = new DevExpress.XtraEditors.LabelControl();
        btnDene = new DevExpress.XtraEditors.SimpleButton();
        lblSonuc = new System.Windows.Forms.Label();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtSunucu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtVeritabani.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new Point(24, 18);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Veritabanı Sunucusu";
        //
        // lblHata
        //
        lblHata.Appearance.ForeColor = Color.Firebrick;
        lblHata.Appearance.Options.UseForeColor = true;
        lblHata.Appearance.Options.UseTextOptions = true;
        lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblHata.Location = new Point(26, 52);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(430, 40);
        //
        // lblSunucu
        //
        lblSunucu.Location = new Point(26, 108);
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Text = "Sunucu";
        //
        // txtSunucu
        //
        txtSunucu.Location = new Point(130, 104);
        txtSunucu.Name = "txtSunucu";
        txtSunucu.Size = new Size(326, 26);
        txtSunucu.TabIndex = 0;
        //
        // lblVeritabani
        //
        lblVeritabani.Location = new Point(26, 146);
        lblVeritabani.Name = "lblVeritabani";
        lblVeritabani.Text = "Veritabanı";
        //
        // txtVeritabani
        //
        txtVeritabani.Location = new Point(130, 142);
        txtVeritabani.Name = "txtVeritabani";
        txtVeritabani.Size = new Size(326, 26);
        txtVeritabani.TabIndex = 1;
        //
        // lblIpucu
        //
        lblIpucu.Appearance.ForeColor = Color.Gray;
        lblIpucu.Appearance.Options.UseForeColor = true;
        lblIpucu.Location = new Point(130, 174);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = @"Ör. .\SQLEXPRESS — veritabanı yoksa program oluşturur.";
        //
        // btnDene
        //
        btnDene.Location = new Point(130, 204);
        btnDene.Name = "btnDene";
        btnDene.Size = new Size(150, 30);
        btnDene.TabIndex = 2;
        btnDene.Text = "Bağlantıyı Dene";
        btnDene.Click += btnDene_Click;
        //
        // lblSonuc
        //
        lblSonuc.Location = new Point(130, 240);
        lblSonuc.Name = "lblSonuc";
        lblSonuc.Size = new Size(326, 40);
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(266, 292);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(364, 292);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 4;
        btnIptal.Text = "Vazgeç";
        //
        // SunucuAyarlariFormu
        //
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 344);
        Controls.Add(lblBaslik);
        Controls.Add(lblHata);
        Controls.Add(lblSunucu);
        Controls.Add(txtSunucu);
        Controls.Add(lblVeritabani);
        Controls.Add(txtVeritabani);
        Controls.Add(lblIpucu);
        Controls.Add(btnDene);
        Controls.Add(lblSonuc);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SunucuAyarlariFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sunucu Ayarları — Nüfus Kayıt Sistemi (Demo)";
        ((System.ComponentModel.ISupportInitialize)txtSunucu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtVeritabani.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblHata;
    private DevExpress.XtraEditors.LabelControl lblSunucu;
    private DevExpress.XtraEditors.TextEdit txtSunucu;
    private DevExpress.XtraEditors.LabelControl lblVeritabani;
    private DevExpress.XtraEditors.TextEdit txtVeritabani;
    private DevExpress.XtraEditors.LabelControl lblIpucu;
    private DevExpress.XtraEditors.SimpleButton btnDene;
    private System.Windows.Forms.Label lblSonuc;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
