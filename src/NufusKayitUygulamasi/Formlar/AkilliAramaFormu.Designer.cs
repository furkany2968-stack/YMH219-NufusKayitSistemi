namespace NufusKayitUygulamasi.Formlar;

partial class AkilliAramaFormu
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
        lblOrnek = new DevExpress.XtraEditors.LabelControl();
        txtCumle = new DevExpress.XtraEditors.TextEdit();
        lblDurum = new System.Windows.Forms.Label();
        lblGizlilik = new System.Windows.Forms.Label();
        btnAra = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtCumle.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new Point(24, 18);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Kimi arıyorsunuz?";
        //
        // lblOrnek
        //
        lblOrnek.Appearance.ForeColor = Color.Gray;
        lblOrnek.Appearance.Options.UseForeColor = true;
        lblOrnek.Location = new Point(26, 52);
        lblOrnek.Name = "lblOrnek";
        lblOrnek.Text = "Ör. Elazığ'da yaşayan 60 yaş üstü evli kadınlar";
        //
        // txtCumle
        //
        txtCumle.Location = new Point(26, 78);
        txtCumle.Name = "txtCumle";
        txtCumle.Size = new Size(508, 26);
        txtCumle.TabIndex = 0;
        //
        // lblDurum
        //
        lblDurum.Location = new Point(23, 112);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(511, 58);
        //
        // lblGizlilik
        //
        lblGizlilik.ForeColor = Color.Gray;
        lblGizlilik.Location = new Point(23, 178);
        lblGizlilik.Name = "lblGizlilik";
        lblGizlilik.Size = new Size(300, 40);
        lblGizlilik.Text = "Yazdığınız cümle Google Gemini'ye gönderilir, kayıtlar gönderilmez. Gerçek kişi bilgisi yazmayın.";
        //
        // btnAra
        //
        btnAra.Location = new Point(344, 182);
        btnAra.Name = "btnAra";
        btnAra.Size = new Size(92, 32);
        btnAra.TabIndex = 1;
        btnAra.Text = "Ara";
        btnAra.Click += btnAra_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(442, 182);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 2;
        btnIptal.Text = "Vazgeç";
        //
        // AkilliAramaFormu
        //
        AcceptButton = btnAra;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 234);
        Controls.Add(lblBaslik);
        Controls.Add(lblOrnek);
        Controls.Add(txtCumle);
        Controls.Add(lblDurum);
        Controls.Add(lblGizlilik);
        Controls.Add(btnAra);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AkilliAramaFormu";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Akıllı Arama (Yapay Zekâ)";
        ((System.ComponentModel.ISupportInitialize)txtCumle.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblOrnek;
    private DevExpress.XtraEditors.TextEdit txtCumle;
    private System.Windows.Forms.Label lblDurum;
    private System.Windows.Forms.Label lblGizlilik;
    private DevExpress.XtraEditors.SimpleButton btnAra;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
