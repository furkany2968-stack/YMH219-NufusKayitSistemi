namespace NufusKayitUygulamasi.Kontroller;

partial class AdresGirisi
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
        lblIl = new DevExpress.XtraEditors.LabelControl();
        cmbIl = new DevExpress.XtraEditors.ComboBoxEdit();
        lblIlce = new DevExpress.XtraEditors.LabelControl();
        cmbIlce = new DevExpress.XtraEditors.ComboBoxEdit();
        lblMahalle = new DevExpress.XtraEditors.LabelControl();
        cmbMahalle = new DevExpress.XtraEditors.ComboBoxEdit();
        lblDetay = new DevExpress.XtraEditors.LabelControl();
        txtDetay = new DevExpress.XtraEditors.TextEdit();
        ((System.ComponentModel.ISupportInitialize)cmbIl.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbIlce.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbMahalle.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtDetay.Properties).BeginInit();
        SuspendLayout();
        //
        // lblIl
        //
        lblIl.Location = new Point(0, 4);
        lblIl.Name = "lblIl";
        lblIl.Text = "İl";
        //
        // cmbIl
        //
        cmbIl.Properties.MaxLength = 40;
        cmbIl.Location = new Point(120, 0);
        cmbIl.Name = "cmbIl";
        cmbIl.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbIl.Size = new Size(200, 26);
        cmbIl.TabIndex = 0;
        cmbIl.TextChanged += cmbIl_TextChanged;
        //
        // lblIlce
        //
        lblIlce.Location = new Point(0, 38);
        lblIlce.Name = "lblIlce";
        lblIlce.Text = "İlçe";
        //
        // cmbIlce
        //
        cmbIlce.Properties.MaxLength = 40;
        cmbIlce.Location = new Point(120, 34);
        cmbIlce.Name = "cmbIlce";
        cmbIlce.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbIlce.Size = new Size(200, 26);
        cmbIlce.TabIndex = 1;
        //
        // lblMahalle
        //
        lblMahalle.Location = new Point(0, 72);
        lblMahalle.Name = "lblMahalle";
        lblMahalle.Text = "Mahalle";
        //
        // cmbMahalle
        //
        cmbMahalle.Properties.MaxLength = 60;
        cmbMahalle.Location = new Point(120, 68);
        cmbMahalle.Name = "cmbMahalle";
        cmbMahalle.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbMahalle.Size = new Size(200, 26);
        cmbMahalle.TabIndex = 2;
        //
        // lblDetay
        //
        lblDetay.Location = new Point(0, 106);
        lblDetay.Name = "lblDetay";
        lblDetay.Text = "Sokak / No";
        //
        // txtDetay
        //
        txtDetay.Location = new Point(120, 102);
        txtDetay.Name = "txtDetay";
        txtDetay.Properties.MaxLength = 80;
        txtDetay.Properties.NullValuePrompt = "ör. Lale Sok. No: 12 D: 3";
        txtDetay.Size = new Size(320, 26);
        txtDetay.TabIndex = 3;
        //
        // AdresGirisi
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(lblIl);
        Controls.Add(cmbIl);
        Controls.Add(lblIlce);
        Controls.Add(cmbIlce);
        Controls.Add(lblMahalle);
        Controls.Add(cmbMahalle);
        Controls.Add(lblDetay);
        Controls.Add(txtDetay);
        Name = "AdresGirisi";
        Size = new Size(444, 130);
        ((System.ComponentModel.ISupportInitialize)cmbIl.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbIlce.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbMahalle.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtDetay.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblIl;
    private DevExpress.XtraEditors.ComboBoxEdit cmbIl;
    private DevExpress.XtraEditors.LabelControl lblIlce;
    private DevExpress.XtraEditors.ComboBoxEdit cmbIlce;
    private DevExpress.XtraEditors.LabelControl lblMahalle;
    private DevExpress.XtraEditors.ComboBoxEdit cmbMahalle;
    private DevExpress.XtraEditors.LabelControl lblDetay;
    private DevExpress.XtraEditors.TextEdit txtDetay;
}
