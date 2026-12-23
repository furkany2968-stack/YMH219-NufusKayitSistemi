namespace NufusKayitUygulamasi.Formlar;

partial class VatandasFormu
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
        lblTc = new DevExpress.XtraEditors.LabelControl();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblCinsiyet = new DevExpress.XtraEditors.LabelControl();
        cmbCinsiyet = new DevExpress.XtraEditors.ComboBoxEdit();
        lblDogum = new DevExpress.XtraEditors.LabelControl();
        dtDogum = new DevExpress.XtraEditors.DateEdit();
        lblDogumYeri = new DevExpress.XtraEditors.LabelControl();
        txtDogumYeri = new DevExpress.XtraEditors.TextEdit();
        lblMeslek = new DevExpress.XtraEditors.LabelControl();
        txtMeslek = new DevExpress.XtraEditors.TextEdit();
        lblKanGrubu = new DevExpress.XtraEditors.LabelControl();
        cmbKanGrubu = new DevExpress.XtraEditors.ComboBoxEdit();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        lblEposta = new DevExpress.XtraEditors.LabelControl();
        txtEposta = new DevExpress.XtraEditors.TextEdit();
        lblAdresBaslik = new DevExpress.XtraEditors.LabelControl();
        adresGirisi = new Kontroller.AdresGirisi();
        lblAdresNot = new DevExpress.XtraEditors.LabelControl();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtDogum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtDogum.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtDogumYeri.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtMeslek.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbKanGrubu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
        SuspendLayout();
        //
        // lblTc
        //
        lblTc.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblTc.Appearance.Options.UseFont = true;
        lblTc.Location = new Point(20, 16);
        lblTc.Name = "lblTc";
        //
        // lblAd / txtAd
        //
        lblAd.Location = new Point(20, 56);
        lblAd.Name = "lblAd";
        lblAd.Text = "Adı";
        txtAd.Location = new Point(140, 52);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 40;
        txtAd.Size = new Size(320, 26);
        txtAd.TabIndex = 0;
        //
        // lblSoyad / txtSoyad
        //
        lblSoyad.Location = new Point(20, 90);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Text = "Soyadı";
        txtSoyad.Location = new Point(140, 86);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Properties.MaxLength = 40;
        txtSoyad.Size = new Size(320, 26);
        txtSoyad.TabIndex = 1;
        //
        // lblCinsiyet / cmbCinsiyet
        //
        lblCinsiyet.Location = new Point(20, 124);
        lblCinsiyet.Name = "lblCinsiyet";
        lblCinsiyet.Text = "Cinsiyeti";
        cmbCinsiyet.Location = new Point(140, 120);
        cmbCinsiyet.Name = "cmbCinsiyet";
        cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbCinsiyet.Properties.Items.AddRange(new object[] { "Erkek", "Kadın" });
        cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbCinsiyet.Size = new Size(160, 26);
        cmbCinsiyet.TabIndex = 2;
        //
        // lblDogum / dtDogum
        //
        lblDogum.Location = new Point(20, 158);
        lblDogum.Name = "lblDogum";
        lblDogum.Text = "Doğum Tarihi";
        dtDogum.EditValue = null;
        dtDogum.Location = new Point(140, 154);
        dtDogum.Name = "dtDogum";
        dtDogum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtDogum.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtDogum.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
        dtDogum.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        dtDogum.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dtDogum.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        dtDogum.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dtDogum.Size = new Size(160, 26);
        dtDogum.TabIndex = 3;
        //
        // lblDogumYeri / txtDogumYeri
        //
        lblDogumYeri.Location = new Point(20, 192);
        lblDogumYeri.Name = "lblDogumYeri";
        lblDogumYeri.Text = "Doğum Yeri";
        txtDogumYeri.Location = new Point(140, 188);
        txtDogumYeri.Name = "txtDogumYeri";
        txtDogumYeri.Properties.MaxLength = 40;
        txtDogumYeri.Size = new Size(320, 26);
        txtDogumYeri.TabIndex = 4;
        //
        // lblMeslek / txtMeslek
        //
        lblMeslek.Location = new Point(20, 226);
        lblMeslek.Name = "lblMeslek";
        lblMeslek.Text = "Meslek";
        txtMeslek.Location = new Point(140, 222);
        txtMeslek.Name = "txtMeslek";
        txtMeslek.Properties.MaxLength = 40;
        txtMeslek.Size = new Size(320, 26);
        txtMeslek.TabIndex = 5;
        //
        // lblKanGrubu / cmbKanGrubu
        //
        lblKanGrubu.Location = new Point(20, 260);
        lblKanGrubu.Name = "lblKanGrubu";
        lblKanGrubu.Text = "Kan Grubu";
        cmbKanGrubu.Location = new Point(140, 256);
        cmbKanGrubu.Name = "cmbKanGrubu";
        cmbKanGrubu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbKanGrubu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbKanGrubu.Size = new Size(160, 26);
        cmbKanGrubu.TabIndex = 6;
        //
        // lblTelefon / txtTelefon
        //
        lblTelefon.Location = new Point(20, 294);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Text = "Telefon";
        txtTelefon.Location = new Point(140, 290);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 14;
        txtTelefon.Properties.NullValuePrompt = "05XXXXXXXXX (isteğe bağlı)";
        txtTelefon.Size = new Size(200, 26);
        txtTelefon.TabIndex = 7;
        //
        // lblEposta / txtEposta
        //
        lblEposta.Location = new Point(20, 328);
        lblEposta.Name = "lblEposta";
        lblEposta.Text = "E-posta";
        txtEposta.Location = new Point(140, 324);
        txtEposta.Name = "txtEposta";
        txtEposta.Properties.MaxLength = 80;
        txtEposta.Properties.NullValuePrompt = "isteğe bağlı";
        txtEposta.Size = new Size(320, 26);
        txtEposta.TabIndex = 8;
        //
        // lblAdresBaslik
        //
        lblAdresBaslik.Appearance.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblAdresBaslik.Appearance.Options.UseFont = true;
        lblAdresBaslik.Location = new Point(20, 370);
        lblAdresBaslik.Name = "lblAdresBaslik";
        lblAdresBaslik.Text = "Yerleşim Yeri Adresi";
        //
        // adresGirisi
        //
        adresGirisi.Location = new Point(20, 398);
        adresGirisi.Name = "adresGirisi";
        adresGirisi.Size = new Size(444, 130);
        adresGirisi.TabIndex = 9;
        //
        // lblAdresNot
        //
        lblAdresNot.Appearance.ForeColor = Color.Gray;
        lblAdresNot.Appearance.Options.UseForeColor = true;
        lblAdresNot.Location = new Point(20, 534);
        lblAdresNot.Name = "lblAdresNot";
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(270, 566);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 10;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(370, 566);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 11;
        btnIptal.Text = "İptal";
        //
        // VatandasFormu
        //
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 614);
        Controls.Add(lblTc);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblSoyad);
        Controls.Add(txtSoyad);
        Controls.Add(lblCinsiyet);
        Controls.Add(cmbCinsiyet);
        Controls.Add(lblDogum);
        Controls.Add(dtDogum);
        Controls.Add(lblDogumYeri);
        Controls.Add(txtDogumYeri);
        Controls.Add(lblMeslek);
        Controls.Add(txtMeslek);
        Controls.Add(lblKanGrubu);
        Controls.Add(cmbKanGrubu);
        Controls.Add(lblTelefon);
        Controls.Add(txtTelefon);
        Controls.Add(lblEposta);
        Controls.Add(txtEposta);
        Controls.Add(lblAdresBaslik);
        Controls.Add(adresGirisi);
        Controls.Add(lblAdresNot);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "VatandasFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtDogum.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtDogum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtDogumYeri.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtMeslek.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbKanGrubu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblTc;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblCinsiyet;
    private DevExpress.XtraEditors.ComboBoxEdit cmbCinsiyet;
    private DevExpress.XtraEditors.LabelControl lblDogum;
    private DevExpress.XtraEditors.DateEdit dtDogum;
    private DevExpress.XtraEditors.LabelControl lblDogumYeri;
    private DevExpress.XtraEditors.TextEdit txtDogumYeri;
    private DevExpress.XtraEditors.LabelControl lblMeslek;
    private DevExpress.XtraEditors.TextEdit txtMeslek;
    private DevExpress.XtraEditors.LabelControl lblKanGrubu;
    private DevExpress.XtraEditors.ComboBoxEdit cmbKanGrubu;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.LabelControl lblEposta;
    private DevExpress.XtraEditors.TextEdit txtEposta;
    private DevExpress.XtraEditors.LabelControl lblAdresBaslik;
    private Kontroller.AdresGirisi adresGirisi;
    private DevExpress.XtraEditors.LabelControl lblAdresNot;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
