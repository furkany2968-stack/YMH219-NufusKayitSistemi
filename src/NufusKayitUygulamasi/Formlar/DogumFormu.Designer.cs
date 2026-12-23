namespace NufusKayitUygulamasi.Formlar;

partial class DogumFormu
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
        lblAnne = new DevExpress.XtraEditors.LabelControl();
        tcAnne = new Kontroller.TcSecici();
        lblBaba = new DevExpress.XtraEditors.LabelControl();
        tcBaba = new Kontroller.TcSecici();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblCinsiyet = new DevExpress.XtraEditors.LabelControl();
        cmbCinsiyet = new DevExpress.XtraEditors.ComboBoxEdit();
        lblTarih = new DevExpress.XtraEditors.LabelControl();
        dtTarih = new DevExpress.XtraEditors.DateEdit();
        lblYer = new DevExpress.XtraEditors.LabelControl();
        txtDogumYeri = new DevExpress.XtraEditors.TextEdit();
        lblNot = new DevExpress.XtraEditors.LabelControl();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtDogumYeri.Properties).BeginInit();
        SuspendLayout();
        //
        // lblAnne / tcAnne
        //
        lblAnne.Location = new Point(20, 20);
        lblAnne.Name = "lblAnne";
        lblAnne.Text = "Anne";
        tcAnne.Location = new Point(130, 16);
        tcAnne.Name = "tcAnne";
        tcAnne.Size = new Size(444, 54);
        tcAnne.TabIndex = 0;
        tcAnne.SecimDegisti += tcAnne_SecimDegisti;
        //
        // lblBaba / tcBaba
        //
        lblBaba.Location = new Point(20, 84);
        lblBaba.Name = "lblBaba";
        lblBaba.Text = "Baba";
        tcBaba.Location = new Point(130, 80);
        tcBaba.Name = "tcBaba";
        tcBaba.Size = new Size(444, 54);
        tcBaba.TabIndex = 1;
        //
        // lblAd / txtAd
        //
        lblAd.Location = new Point(20, 152);
        lblAd.Name = "lblAd";
        lblAd.Text = "Bebeğin adı";
        txtAd.Location = new Point(130, 148);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 40;
        txtAd.Size = new Size(250, 26);
        txtAd.TabIndex = 2;
        //
        // lblCinsiyet / cmbCinsiyet
        //
        lblCinsiyet.Location = new Point(20, 186);
        lblCinsiyet.Name = "lblCinsiyet";
        lblCinsiyet.Text = "Cinsiyeti";
        cmbCinsiyet.Location = new Point(130, 182);
        cmbCinsiyet.Name = "cmbCinsiyet";
        cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbCinsiyet.Properties.Items.AddRange(new object[] { "Erkek", "Kadın" });
        cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbCinsiyet.Size = new Size(160, 26);
        cmbCinsiyet.TabIndex = 3;
        //
        // lblTarih / dtTarih
        //
        lblTarih.Location = new Point(20, 220);
        lblTarih.Name = "lblTarih";
        lblTarih.Text = "Doğum tarihi";
        dtTarih.EditValue = null;
        dtTarih.Location = new Point(130, 216);
        dtTarih.Name = "dtTarih";
        dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
        dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        dtTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dtTarih.Size = new Size(160, 26);
        dtTarih.TabIndex = 4;
        //
        // lblYer / txtDogumYeri
        //
        lblYer.Location = new Point(20, 254);
        lblYer.Name = "lblYer";
        lblYer.Text = "Doğum yeri";
        txtDogumYeri.Location = new Point(130, 250);
        txtDogumYeri.Name = "txtDogumYeri";
        txtDogumYeri.Properties.MaxLength = 40;
        txtDogumYeri.Size = new Size(250, 26);
        txtDogumYeri.TabIndex = 5;
        //
        // lblNot
        //
        lblNot.Appearance.ForeColor = Color.Gray;
        lblNot.Appearance.Options.UseForeColor = true;
        lblNot.Location = new Point(20, 292);
        lblNot.Name = "lblNot";
        lblNot.Text = "Bebeğe yeni T.C. numarası verilir. Soyadı babadan (yoksa anneden), adresi anneden alınır.";
        //
        // btnKaydet / btnIptal
        //
        btnKaydet.Location = new Point(384, 326);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 6;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(482, 326);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 7;
        btnIptal.Text = "İptal";
        //
        // DogumFormu
        //
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(596, 374);
        Controls.Add(lblAnne);
        Controls.Add(tcAnne);
        Controls.Add(lblBaba);
        Controls.Add(tcBaba);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblCinsiyet);
        Controls.Add(cmbCinsiyet);
        Controls.Add(lblTarih);
        Controls.Add(dtTarih);
        Controls.Add(lblYer);
        Controls.Add(txtDogumYeri);
        Controls.Add(lblNot);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DogumFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doğum Bildirimi";
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtDogumYeri.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAnne;
    private Kontroller.TcSecici tcAnne;
    private DevExpress.XtraEditors.LabelControl lblBaba;
    private Kontroller.TcSecici tcBaba;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblCinsiyet;
    private DevExpress.XtraEditors.ComboBoxEdit cmbCinsiyet;
    private DevExpress.XtraEditors.LabelControl lblTarih;
    private DevExpress.XtraEditors.DateEdit dtTarih;
    private DevExpress.XtraEditors.LabelControl lblYer;
    private DevExpress.XtraEditors.TextEdit txtDogumYeri;
    private DevExpress.XtraEditors.LabelControl lblNot;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
