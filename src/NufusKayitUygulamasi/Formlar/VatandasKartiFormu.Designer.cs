namespace NufusKayitUygulamasi.Formlar;

partial class VatandasKartiFormu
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
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAlt = new DevExpress.XtraEditors.LabelControl();
        sekmeler = new DevExpress.XtraTab.XtraTabControl();
        tabKimlik = new DevExpress.XtraTab.XtraTabPage();
        gridKimlik = new DevExpress.XtraGrid.GridControl();
        viewKimlik = new DevExpress.XtraGrid.Views.Grid.GridView();
        tabAdres = new DevExpress.XtraTab.XtraTabPage();
        gridAdres = new DevExpress.XtraGrid.GridControl();
        viewAdres = new DevExpress.XtraGrid.Views.Grid.GridView();
        tabAile = new DevExpress.XtraTab.XtraTabPage();
        gridAile = new DevExpress.XtraGrid.GridControl();
        viewAile = new DevExpress.XtraGrid.Views.Grid.GridView();
        tabHane = new DevExpress.XtraTab.XtraTabPage();
        gridHane = new DevExpress.XtraGrid.GridControl();
        viewHane = new DevExpress.XtraGrid.Views.Grid.GridView();
        tabIslem = new DevExpress.XtraTab.XtraTabPage();
        gridIslem = new DevExpress.XtraGrid.GridControl();
        viewIslem = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        btnNko = new DevExpress.XtraEditors.SimpleButton();
        btnAko = new DevExpress.XtraEditors.SimpleButton();
        btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)sekmeler).BeginInit();
        sekmeler.SuspendLayout();
        tabKimlik.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridKimlik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewKimlik).BeginInit();
        tabAdres.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridAdres).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewAdres).BeginInit();
        tabAile.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridAile).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewAile).BeginInit();
        tabHane.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHane).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewHane).BeginInit();
        tabIslem.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridIslem).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewIslem).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlAlt.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(lblAlt);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(860, 76);
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new Point(16, 10);
        lblBaslik.Name = "lblBaslik";
        //
        // lblAlt
        //
        lblAlt.Appearance.Options.UseForeColor = true;
        lblAlt.Location = new Point(18, 46);
        lblAlt.Name = "lblAlt";
        //
        // sekmeler
        //
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.Name = "sekmeler";
        sekmeler.SelectedTabPage = tabKimlik;
        sekmeler.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tabKimlik, tabAdres, tabAile, tabHane, tabIslem });
        //
        // tabKimlik
        //
        tabKimlik.Controls.Add(gridKimlik);
        tabKimlik.Name = "tabKimlik";
        tabKimlik.Text = "Kimlik";
        gridKimlik.Dock = DockStyle.Fill;
        gridKimlik.MainView = viewKimlik;
        gridKimlik.Name = "gridKimlik";
        gridKimlik.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewKimlik });
        viewKimlik.GridControl = gridKimlik;
        viewKimlik.Name = "viewKimlik";
        viewKimlik.OptionsBehavior.Editable = false;
        viewKimlik.OptionsView.ShowGroupPanel = false;
        viewKimlik.OptionsView.ShowIndicator = false;
        viewKimlik.OptionsCustomization.AllowSort = false;
        //
        // tabAdres
        //
        tabAdres.Controls.Add(gridAdres);
        tabAdres.Name = "tabAdres";
        tabAdres.Text = "Adres";
        gridAdres.Dock = DockStyle.Fill;
        gridAdres.MainView = viewAdres;
        gridAdres.Name = "gridAdres";
        gridAdres.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewAdres });
        viewAdres.GridControl = gridAdres;
        viewAdres.Name = "viewAdres";
        viewAdres.OptionsBehavior.Editable = false;
        viewAdres.OptionsView.ShowGroupPanel = false;
        viewAdres.OptionsView.ShowIndicator = false;
        viewAdres.OptionsCustomization.AllowSort = false;
        //
        // tabAile
        //
        tabAile.Controls.Add(gridAile);
        tabAile.Name = "tabAile";
        tabAile.Text = "Aile";
        gridAile.Dock = DockStyle.Fill;
        gridAile.MainView = viewAile;
        gridAile.Name = "gridAile";
        gridAile.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewAile });
        viewAile.GridControl = gridAile;
        viewAile.Name = "viewAile";
        viewAile.OptionsBehavior.Editable = false;
        viewAile.OptionsView.ShowGroupPanel = false;
        viewAile.OptionsView.ShowIndicator = false;
        viewAile.DoubleClick += viewAile_DoubleClick;
        //
        // tabHane
        //
        tabHane.Controls.Add(gridHane);
        tabHane.Name = "tabHane";
        tabHane.Text = "Hane";
        gridHane.Dock = DockStyle.Fill;
        gridHane.MainView = viewHane;
        gridHane.Name = "gridHane";
        gridHane.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewHane });
        viewHane.GridControl = gridHane;
        viewHane.Name = "viewHane";
        viewHane.OptionsBehavior.Editable = false;
        viewHane.OptionsView.ShowGroupPanel = false;
        viewHane.OptionsView.ShowIndicator = false;
        viewHane.DoubleClick += viewHane_DoubleClick;
        //
        // tabIslem
        //
        tabIslem.Controls.Add(gridIslem);
        tabIslem.Name = "tabIslem";
        tabIslem.Text = "İşlem Geçmişi";
        gridIslem.Dock = DockStyle.Fill;
        gridIslem.MainView = viewIslem;
        gridIslem.Name = "gridIslem";
        gridIslem.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewIslem });
        viewIslem.GridControl = gridIslem;
        viewIslem.Name = "viewIslem";
        viewIslem.OptionsBehavior.Editable = false;
        viewIslem.OptionsView.ShowGroupPanel = false;
        viewIslem.OptionsView.ShowIndicator = false;
        //
        // pnlAlt
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnNko);
        pnlAlt.Controls.Add(btnAko);
        pnlAlt.Controls.Add(btnDuzenle);
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(860, 56);
        //
        // btnNko
        //
        btnNko.Location = new Point(14, 12);
        btnNko.Name = "btnNko";
        btnNko.Size = new Size(170, 32);
        btnNko.Text = "Nüfus Kayıt Örneği";
        btnNko.Click += btnNko_Click;
        //
        // btnAko
        //
        btnAko.Location = new Point(192, 12);
        btnAko.Name = "btnAko";
        btnAko.Size = new Size(170, 32);
        btnAko.Text = "Aile Kayıt Örneği";
        btnAko.Click += btnAko_Click;
        //
        // btnDuzenle
        //
        btnDuzenle.Location = new Point(370, 12);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(120, 32);
        btnDuzenle.Text = "Düzenle";
        btnDuzenle.Click += btnDuzenle_Click;
        //
        // btnKapat
        //
        btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKapat.DialogResult = DialogResult.Cancel;
        btnKapat.Location = new Point(754, 12);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(92, 32);
        btnKapat.Text = "Kapat";
        //
        // VatandasKartiFormu
        //
        CancelButton = btnKapat;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 580);
        Controls.Add(sekmeler);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        MinimizeBox = false;
        MinimumSize = new Size(700, 450);
        Name = "VatandasKartiFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vatandaş Kartı";
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridKimlik).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewKimlik).EndInit();
        tabKimlik.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridAdres).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewAdres).EndInit();
        tabAdres.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridAile).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewAile).EndInit();
        tabAile.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHane).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewHane).EndInit();
        tabHane.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridIslem).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewIslem).EndInit();
        tabIslem.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)sekmeler).EndInit();
        sekmeler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblAlt;
    private DevExpress.XtraTab.XtraTabControl sekmeler;
    private DevExpress.XtraTab.XtraTabPage tabKimlik;
    private DevExpress.XtraGrid.GridControl gridKimlik;
    private DevExpress.XtraGrid.Views.Grid.GridView viewKimlik;
    private DevExpress.XtraTab.XtraTabPage tabAdres;
    private DevExpress.XtraGrid.GridControl gridAdres;
    private DevExpress.XtraGrid.Views.Grid.GridView viewAdres;
    private DevExpress.XtraTab.XtraTabPage tabAile;
    private DevExpress.XtraGrid.GridControl gridAile;
    private DevExpress.XtraGrid.Views.Grid.GridView viewAile;
    private DevExpress.XtraTab.XtraTabPage tabHane;
    private DevExpress.XtraGrid.GridControl gridHane;
    private DevExpress.XtraGrid.Views.Grid.GridView viewHane;
    private DevExpress.XtraTab.XtraTabPage tabIslem;
    private DevExpress.XtraGrid.GridControl gridIslem;
    private DevExpress.XtraGrid.Views.Grid.GridView viewIslem;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.SimpleButton btnNko;
    private DevExpress.XtraEditors.SimpleButton btnAko;
    private DevExpress.XtraEditors.SimpleButton btnDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
}
