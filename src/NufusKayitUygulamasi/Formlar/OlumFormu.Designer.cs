namespace NufusKayitUygulamasi.Formlar;

partial class OlumFormu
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
        lblTarih = new DevExpress.XtraEditors.LabelControl();
        dtTarih = new DevExpress.XtraEditors.DateEdit();
        lblNot = new DevExpress.XtraEditors.LabelControl();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
        SuspendLayout();
        //
        // lblKisi / tcKisi
        //
        lblKisi.Location = new Point(20, 20);
        lblKisi.Name = "lblKisi";
        lblKisi.Text = "Vefat eden";
        tcKisi.Location = new Point(130, 16);
        tcKisi.Name = "tcKisi";
        tcKisi.Size = new Size(444, 54);
        tcKisi.TabIndex = 0;
        //
        // lblTarih / dtTarih
        //
        lblTarih.Location = new Point(20, 88);
        lblTarih.Name = "lblTarih";
        lblTarih.Text = "Ölüm tarihi";
        dtTarih.EditValue = null;
        dtTarih.Location = new Point(130, 84);
        dtTarih.Name = "dtTarih";
        dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
        dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        dtTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dtTarih.Size = new Size(160, 26);
        dtTarih.TabIndex = 1;
        //
        // lblNot
        //
        lblNot.Appearance.ForeColor = Color.Gray;
        lblNot.Appearance.Options.UseForeColor = true;
        lblNot.Location = new Point(20, 124);
        lblNot.Name = "lblNot";
        lblNot.Text = "Kişi evliyse yaşayan eşinin medeni hali \"Dul\" olarak güncellenir.";
        //
        // btnKaydet / btnIptal
        //
        btnKaydet.Location = new Point(384, 158);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(92, 32);
        btnKaydet.TabIndex = 2;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(482, 158);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.TabIndex = 3;
        btnIptal.Text = "İptal";
        //
        // OlumFormu
        //
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(596, 206);
        Controls.Add(lblKisi);
        Controls.Add(tcKisi);
        Controls.Add(lblTarih);
        Controls.Add(dtTarih);
        Controls.Add(lblNot);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OlumFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ölüm Bildirimi";
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKisi;
    private Kontroller.TcSecici tcKisi;
    private DevExpress.XtraEditors.LabelControl lblTarih;
    private DevExpress.XtraEditors.DateEdit dtTarih;
    private DevExpress.XtraEditors.LabelControl lblNot;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
