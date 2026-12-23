namespace NufusKayitUygulamasi.Kontroller;

partial class TcSecici
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        txtTc = new DevExpress.XtraEditors.TextEdit();
        btnBul = new DevExpress.XtraEditors.SimpleButton();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)txtTc.Properties).BeginInit();
        SuspendLayout();
        //
        // txtTc
        //
        txtTc.Location = new Point(0, 0);
        txtTc.Name = "txtTc";
        txtTc.Properties.NullValuePrompt = "T.C. no veya ad soyad";
        txtTc.Properties.MaxLength = 60;
        txtTc.Size = new Size(250, 26);
        txtTc.TabIndex = 0;
        txtTc.KeyDown += txtTc_KeyDown;
        txtTc.TextChanged += txtTc_TextChanged;
        //
        // btnBul
        //
        btnBul.Location = new Point(256, 0);
        btnBul.Name = "btnBul";
        btnBul.Size = new Size(64, 26);
        btnBul.TabIndex = 1;
        btnBul.Text = "Bul";
        btnBul.Click += btnBul_Click;
        //
        // lblAd
        //
        lblAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblAd.Location = new Point(2, 31);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(440, 20);
        //
        // TcSecici
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(txtTc);
        Controls.Add(btnBul);
        Controls.Add(lblAd);
        Name = "TcSecici";
        Size = new Size(444, 54);
        Load += TcSecici_Load;
        ((System.ComponentModel.ISupportInitialize)txtTc.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.TextEdit txtTc;
    private DevExpress.XtraEditors.SimpleButton btnBul;
    private DevExpress.XtraEditors.LabelControl lblAd;
}
