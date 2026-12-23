namespace NufusKayitUygulamasi.Formlar;

partial class AdresFormu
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
        lblKisi = new DevExpress.XtraEditors.LabelControl();
        tcKisi = new Kontroller.TcSecici();
        lblMevcut = new DevExpress.XtraEditors.LabelControl();
        lblYeni = new DevExpress.XtraEditors.LabelControl();
        adresGirisi = new Kontroller.AdresGirisi();
        chkHane = new DevExpress.XtraEditors.CheckEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)chkHane.Properties).BeginInit();
        SuspendLayout();
        //
        // lblKisi / tcKisi
        //
        lblKisi.Location = new Point(20, 20);
        lblKisi.Name = "lblKisi";
        lblKisi.Text = "Kişi";
        tcKisi.Location = new Point(130, 16);
        tcKisi.Name = "tcKisi";
        tcKisi.Size = new Size(444, 54);
        tcKisi.TabIndex = 0;
        tcKisi.SecimDegisti += tcKisi_SecimDegisti;
        //
        // lblMevcut
        //
        lblMevcut.Appearance.ForeColor = Color.Gray;
        lblMevcut.Appearance.Options.UseForeColor = true;
        lblMevcut.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblMevcut.Location = new Point(20, 80);
        lblMevcut.Name = "lblMevcut";
        lblMevcut.Size = new Size(554, 20);
        //
        // lblYeni
        //
        lblYeni.Appearance.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblYeni.Appearance.Options.UseFont = true;
        lblYeni.Location = new Point(20, 112);
        lblYeni.Name = "lblYeni";
        lblYeni.Text = "Yeni adres";
        //
        // adresGirisi
        //
        adresGirisi.Location = new Point(20, 140);
        adresGirisi.Name = "adresGirisi";
        adresGirisi.Size = new Size(444, 130);
        adresGirisi.TabIndex = 1;
        //
        // chkHane
        //
        chkHane.Location = new Point(18, 280);
        chkHane.Name = "chkHane";
        chkHane.Properties.Caption = "Hanedeki diğer kişileri de taşı";
        chkHane.Size = new Size(400, 24);
        chkHane.TabIndex = 2;
        //
        // btnKaydet / btnIptal
        //
        btnKaydet.Location = new Point(384, 318);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(482, 318);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 4;
        btnIptal.Text = "İptal";
        //
        // AdresFormu
        //
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(596, 366);
        Controls.Add(lblKisi);
        Controls.Add(tcKisi);
        Controls.Add(lblMevcut);
        Controls.Add(lblYeni);
        Controls.Add(adresGirisi);
        Controls.Add(chkHane);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AdresFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Adres Değişikliği";
        ((System.ComponentModel.ISupportInitialize)chkHane.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKisi;
    private Kontroller.TcSecici tcKisi;
    private DevExpress.XtraEditors.LabelControl lblMevcut;
    private DevExpress.XtraEditors.LabelControl lblYeni;
    private Kontroller.AdresGirisi adresGirisi;
    private DevExpress.XtraEditors.CheckEdit chkHane;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
