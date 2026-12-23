namespace NufusKayitUygulamasi.Formlar;

partial class EvlilikFormu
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
        lblKisi1 = new DevExpress.XtraEditors.LabelControl();
        tcKisi1 = new Kontroller.TcSecici();
        lblKisi2 = new DevExpress.XtraEditors.LabelControl();
        tcKisi2 = new Kontroller.TcSecici();
        lblTarih = new DevExpress.XtraEditors.LabelControl();
        dtTarih = new DevExpress.XtraEditors.DateEdit();
        lblOnizleme = new DevExpress.XtraEditors.LabelControl();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
        SuspendLayout();
        //
        // lblKisi1 / tcKisi1
        //
        lblKisi1.Location = new Point(20, 20);
        lblKisi1.Name = "lblKisi1";
        lblKisi1.Text = "1. kişi";
        tcKisi1.Location = new Point(130, 16);
        tcKisi1.Name = "tcKisi1";
        tcKisi1.Size = new Size(444, 54);
        tcKisi1.TabIndex = 0;
        tcKisi1.SecimDegisti += Secim_Degisti;
        //
        // lblKisi2 / tcKisi2
        //
        lblKisi2.Location = new Point(20, 84);
        lblKisi2.Name = "lblKisi2";
        lblKisi2.Text = "2. kişi";
        tcKisi2.Location = new Point(130, 80);
        tcKisi2.Name = "tcKisi2";
        tcKisi2.Size = new Size(444, 54);
        tcKisi2.TabIndex = 1;
        tcKisi2.SecimDegisti += Secim_Degisti;
        //
        // lblTarih / dtTarih
        //
        lblTarih.Location = new Point(20, 152);
        lblTarih.Name = "lblTarih";
        lblTarih.Text = "Evlilik tarihi";
        dtTarih.EditValue = null;
        dtTarih.Location = new Point(130, 148);
        dtTarih.Name = "dtTarih";
        dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
        dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        dtTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dtTarih.Size = new Size(160, 26);
        dtTarih.TabIndex = 2;
        //
        // lblOnizleme
        //
        lblOnizleme.Appearance.ForeColor = Color.SteelBlue;
        lblOnizleme.Appearance.Options.UseForeColor = true;
        lblOnizleme.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblOnizleme.Location = new Point(20, 190);
        lblOnizleme.Name = "lblOnizleme";
        lblOnizleme.Size = new Size(554, 20);
        //
        // btnKaydet / btnIptal
        //
        btnKaydet.Location = new Point(384, 224);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(482, 224);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 4;
        btnIptal.Text = "İptal";
        //
        // EvlilikFormu
        //
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(596, 272);
        Controls.Add(lblKisi1);
        Controls.Add(tcKisi1);
        Controls.Add(lblKisi2);
        Controls.Add(tcKisi2);
        Controls.Add(lblTarih);
        Controls.Add(dtTarih);
        Controls.Add(lblOnizleme);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EvlilikFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Evlilik Kaydı";
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKisi1;
    private Kontroller.TcSecici tcKisi1;
    private DevExpress.XtraEditors.LabelControl lblKisi2;
    private Kontroller.TcSecici tcKisi2;
    private DevExpress.XtraEditors.LabelControl lblTarih;
    private DevExpress.XtraEditors.DateEdit dtTarih;
    private DevExpress.XtraEditors.LabelControl lblOnizleme;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
