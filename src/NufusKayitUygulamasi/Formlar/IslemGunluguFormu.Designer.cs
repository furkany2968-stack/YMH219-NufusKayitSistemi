namespace NufusKayitUygulamasi.Formlar;

partial class IslemGunluguFormu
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
        sekmeler = new DevExpress.XtraTab.XtraTabControl();
        tabIslem = new DevExpress.XtraTab.XtraTabPage();
        gridIslem = new DevExpress.XtraGrid.GridControl();
        viewIslem = new DevExpress.XtraGrid.Views.Grid.GridView();
        tabGunluk = new DevExpress.XtraTab.XtraTabPage();
        gridGunluk = new DevExpress.XtraGrid.GridControl();
        viewGunluk = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)sekmeler).BeginInit();
        sekmeler.SuspendLayout();
        tabIslem.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridIslem).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewIslem).BeginInit();
        tabGunluk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridGunluk).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewGunluk).BeginInit();
        SuspendLayout();
        //
        // sekmeler
        //
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.Name = "sekmeler";
        sekmeler.SelectedTabPage = tabIslem;
        sekmeler.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tabIslem, tabGunluk });
        //
        // tabIslem
        //
        tabIslem.Controls.Add(gridIslem);
        tabIslem.Name = "tabIslem";
        tabIslem.Text = "İşlem Kayıtları";
        gridIslem.Dock = DockStyle.Fill;
        gridIslem.MainView = viewIslem;
        gridIslem.Name = "gridIslem";
        gridIslem.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewIslem });
        viewIslem.GridControl = gridIslem;
        viewIslem.Name = "viewIslem";
        viewIslem.OptionsBehavior.Editable = false;
        viewIslem.OptionsFind.AlwaysVisible = true;
        viewIslem.OptionsView.ShowGroupPanel = true;
        //
        // tabGunluk
        //
        tabGunluk.Controls.Add(gridGunluk);
        tabGunluk.Name = "tabGunluk";
        tabGunluk.Text = "Sistem Günlüğü";
        gridGunluk.Dock = DockStyle.Fill;
        gridGunluk.MainView = viewGunluk;
        gridGunluk.Name = "gridGunluk";
        gridGunluk.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewGunluk });
        viewGunluk.GridControl = gridGunluk;
        viewGunluk.Name = "viewGunluk";
        viewGunluk.OptionsBehavior.Editable = false;
        viewGunluk.OptionsFind.AlwaysVisible = true;
        viewGunluk.OptionsView.ShowGroupPanel = false;
        //
        // IslemGunluguFormu
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 560);
        Controls.Add(sekmeler);
        Name = "IslemGunluguFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "İşlem Günlüğü";
        ((System.ComponentModel.ISupportInitialize)gridIslem).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewIslem).EndInit();
        tabIslem.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridGunluk).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewGunluk).EndInit();
        tabGunluk.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)sekmeler).EndInit();
        sekmeler.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraTab.XtraTabControl sekmeler;
    private DevExpress.XtraTab.XtraTabPage tabIslem;
    private DevExpress.XtraGrid.GridControl gridIslem;
    private DevExpress.XtraGrid.Views.Grid.GridView viewIslem;
    private DevExpress.XtraTab.XtraTabPage tabGunluk;
    private DevExpress.XtraGrid.GridControl gridGunluk;
    private DevExpress.XtraGrid.Views.Grid.GridView viewGunluk;
}
