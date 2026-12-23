namespace NufusKayitUygulamasi.Formlar;

partial class KisiSecFormu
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
        gridKisiler = new DevExpress.XtraGrid.GridControl();
        gridViewKisiler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        btnSec = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)gridKisiler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKisiler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlAlt.SuspendLayout();
        SuspendLayout();
        //
        // gridKisiler
        //
        gridKisiler.Dock = DockStyle.Fill;
        gridKisiler.MainView = gridViewKisiler;
        gridKisiler.Name = "gridKisiler";
        gridKisiler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewKisiler });
        //
        // gridViewKisiler
        //
        gridViewKisiler.GridControl = gridKisiler;
        gridViewKisiler.Name = "gridViewKisiler";
        gridViewKisiler.OptionsBehavior.Editable = false;
        gridViewKisiler.OptionsView.ShowGroupPanel = false;
        gridViewKisiler.OptionsView.ShowIndicator = false;
        gridViewKisiler.DoubleClick += gridViewKisiler_DoubleClick;
        //
        // pnlAlt
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(lblBilgi);
        pnlAlt.Controls.Add(btnSec);
        pnlAlt.Controls.Add(btnIptal);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(820, 52);
        //
        // lblBilgi
        //
        lblBilgi.Location = new Point(12, 17);
        lblBilgi.Name = "lblBilgi";
        //
        // btnSec
        //
        btnSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSec.Location = new Point(616, 10);
        btnSec.Name = "btnSec";
        btnSec.Size = new Size(92, 32);
        btnSec.Text = "Seç";
        btnSec.Click += btnSec_Click;
        //
        // btnIptal
        //
        btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(716, 10);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(92, 32);
        btnIptal.Text = "İptal";
        //
        // KisiSecFormu
        //
        AcceptButton = btnSec;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 420);
        Controls.Add(gridKisiler);
        Controls.Add(pnlAlt);
        MinimizeBox = false;
        Name = "KisiSecFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kişi Seç";
        ((System.ComponentModel.ISupportInitialize)gridKisiler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKisiler).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraGrid.GridControl gridKisiler;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewKisiler;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.SimpleButton btnSec;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
