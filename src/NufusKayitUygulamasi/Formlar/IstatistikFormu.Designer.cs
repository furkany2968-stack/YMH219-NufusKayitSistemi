namespace NufusKayitUygulamasi.Formlar;

partial class IstatistikFormu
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
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        tablo = new TableLayoutPanel();
        chartCinsiyet = new DevExpress.XtraCharts.ChartControl();
        chartYas = new DevExpress.XtraCharts.ChartControl();
        chartIl = new DevExpress.XtraCharts.ChartControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chartCinsiyet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartYas).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartIl).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblOzet);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(14, 10, 14, 6);
        pnlUst.Size = new Size(1180, 104);
        //
        // lblOzet
        //
        lblOzet.Appearance.Font = new Font("Segoe UI", 10.5F);
        lblOzet.Appearance.Options.UseFont = true;
        lblOzet.Dock = DockStyle.Fill;
        lblOzet.Name = "lblOzet";
        //
        // tablo
        //
        tablo.ColumnCount = 3;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tablo.Controls.Add(chartCinsiyet, 0, 0);
        tablo.Controls.Add(chartYas, 1, 0);
        tablo.Controls.Add(chartIl, 2, 0);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.RowCount = 1;
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // chartCinsiyet
        //
        chartCinsiyet.Dock = DockStyle.Fill;
        chartCinsiyet.Name = "chartCinsiyet";
        //
        // chartYas
        //
        chartYas.Dock = DockStyle.Fill;
        chartYas.Name = "chartYas";
        //
        // chartIl
        //
        chartIl.Dock = DockStyle.Fill;
        chartIl.Name = "chartIl";
        //
        // IstatistikFormu
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 600);
        Controls.Add(tablo);
        Controls.Add(pnlUst);
        MinimumSize = new Size(900, 500);
        Name = "IstatistikFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nüfus İstatistikleri";
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)chartCinsiyet).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartYas).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartIl).EndInit();
        tablo.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private TableLayoutPanel tablo;
    private DevExpress.XtraCharts.ChartControl chartCinsiyet;
    private DevExpress.XtraCharts.ChartControl chartYas;
    private DevExpress.XtraCharts.ChartControl chartIl;
}
