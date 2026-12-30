namespace NufusKayitUygulamasi.Formlar;

partial class AnaForm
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
        ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
        bbiYeni = new DevExpress.XtraBars.BarButtonItem();
        bbiKart = new DevExpress.XtraBars.BarButtonItem();
        bbiAkilliArama = new DevExpress.XtraBars.BarButtonItem();
        bbiAramaTemizle = new DevExpress.XtraBars.BarButtonItem();
        bbiDuzenle = new DevExpress.XtraBars.BarButtonItem();
        bbiSil = new DevExpress.XtraBars.BarButtonItem();
        bciVefat = new DevExpress.XtraBars.BarCheckItem();
        bbiDogum = new DevExpress.XtraBars.BarButtonItem();
        bbiEvlilik = new DevExpress.XtraBars.BarButtonItem();
        bbiBosanma = new DevExpress.XtraBars.BarButtonItem();
        bbiOlum = new DevExpress.XtraBars.BarButtonItem();
        bbiAdres = new DevExpress.XtraBars.BarButtonItem();
        bbiNko = new DevExpress.XtraBars.BarButtonItem();
        bbiAko = new DevExpress.XtraBars.BarButtonItem();
        bbiIstatistik = new DevExpress.XtraBars.BarButtonItem();
        bbiGunluk = new DevExpress.XtraBars.BarButtonItem();
        bbiSifirla = new DevExpress.XtraBars.BarButtonItem();
        bbiDisaAktar = new DevExpress.XtraBars.BarButtonItem();
        bsiSunucu = new DevExpress.XtraBars.BarStaticItem();
        bbiCikis = new DevExpress.XtraBars.BarButtonItem();
        bsiNufus = new DevExpress.XtraBars.BarStaticItem();
        bsiPersonel = new DevExpress.XtraBars.BarStaticItem();
        bsiSonIslem = new DevExpress.XtraBars.BarStaticItem();
        rpVatandas = new DevExpress.XtraBars.Ribbon.RibbonPage();
        rpgKayit = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpgGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpgArama = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpIslemler = new DevExpress.XtraBars.Ribbon.RibbonPage();
        rpgOlaylar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPage();
        rpgBelgeler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpgAnaliz = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpSistem = new DevExpress.XtraBars.Ribbon.RibbonPage();
        rpgSistem = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        statusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        gridVatandaslar = new DevExpress.XtraGrid.GridControl();
        gridViewVatandaslar = new DevExpress.XtraGrid.Views.Grid.GridView();
        colTc = new DevExpress.XtraGrid.Columns.GridColumn();
        colAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colSoyad = new DevExpress.XtraGrid.Columns.GridColumn();
        colCinsiyet = new DevExpress.XtraGrid.Columns.GridColumn();
        colDogum = new DevExpress.XtraGrid.Columns.GridColumn();
        colYas = new DevExpress.XtraGrid.Columns.GridColumn();
        colMedeniHal = new DevExpress.XtraGrid.Columns.GridColumn();
        colIl = new DevExpress.XtraGrid.Columns.GridColumn();
        colIlce = new DevExpress.XtraGrid.Columns.GridColumn();
        colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridVatandaslar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewVatandaslar).BeginInit();
        SuspendLayout();
        //
        // ribbon
        //
        ribbon.ExpandCollapseItem.Id = 0;
        ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            ribbon.ExpandCollapseItem, bbiYeni, bbiKart, bbiDuzenle, bbiSil, bciVefat,
            bbiDogum, bbiEvlilik, bbiBosanma, bbiOlum, bbiAdres,
            bbiNko, bbiAko, bbiIstatistik, bbiGunluk, bbiSifirla, bbiCikis,
            bsiNufus, bsiPersonel, bsiSonIslem, bbiDisaAktar, bsiSunucu, bbiAkilliArama, bbiAramaTemizle });
        ribbon.Location = new Point(0, 0);
        ribbon.MaxItemId = 24;
        ribbon.Name = "ribbon";
        ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { rpVatandas, rpIslemler, rpRaporlar, rpSistem });
        ribbon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
        ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbon.ShowToolbarCustomizeItem = false;
        ribbon.Toolbar.ShowCustomizeItem = false;
        ribbon.StatusBar = statusBar;
        //
        // Vatandaş sayfası düğmeleri
        //
        bbiYeni.Caption = "Yeni Kayıt";
        bbiYeni.Id = 1;
        bbiYeni.Name = "bbiYeni";
        bbiYeni.ItemClick += bbiYeni_ItemClick;
        bbiKart.Caption = "Kartı Aç";
        bbiKart.Id = 2;
        bbiKart.Name = "bbiKart";
        bbiKart.ItemClick += bbiKart_ItemClick;
        bbiDuzenle.Caption = "Düzenle";
        bbiDuzenle.Id = 3;
        bbiDuzenle.Name = "bbiDuzenle";
        bbiDuzenle.ItemClick += bbiDuzenle_ItemClick;
        bbiSil.Caption = "Sil";
        bbiSil.Id = 4;
        bbiSil.Name = "bbiSil";
        bbiSil.ItemClick += bbiSil_ItemClick;
        bciVefat.Caption = "Vefat edenleri göster";
        bciVefat.Id = 5;
        bciVefat.Name = "bciVefat";
        bciVefat.CheckedChanged += bciVefat_CheckedChanged;
        bbiAkilliArama.Caption = "Akıllı Arama";
        bbiAkilliArama.Hint = "Aradığınız kişileri Türkçe bir cümleyle tarif edin.";
        bbiAkilliArama.Id = 22;
        bbiAkilliArama.Name = "bbiAkilliArama";
        bbiAkilliArama.ItemClick += bbiAkilliArama_ItemClick;
        bbiAramaTemizle.Caption = "Aramayı Temizle";
        bbiAramaTemizle.Enabled = false;
        bbiAramaTemizle.Id = 23;
        bbiAramaTemizle.Name = "bbiAramaTemizle";
        bbiAramaTemizle.ItemClick += bbiAramaTemizle_ItemClick;
        //
        // İşlemler sayfası düğmeleri
        //
        bbiDogum.Caption = "Doğum";
        bbiDogum.Id = 6;
        bbiDogum.Name = "bbiDogum";
        bbiDogum.ItemClick += bbiDogum_ItemClick;
        bbiEvlilik.Caption = "Evlilik";
        bbiEvlilik.Id = 7;
        bbiEvlilik.Name = "bbiEvlilik";
        bbiEvlilik.ItemClick += bbiEvlilik_ItemClick;
        bbiBosanma.Caption = "Boşanma";
        bbiBosanma.Id = 8;
        bbiBosanma.Name = "bbiBosanma";
        bbiBosanma.ItemClick += bbiBosanma_ItemClick;
        bbiOlum.Caption = "Ölüm";
        bbiOlum.Id = 9;
        bbiOlum.Name = "bbiOlum";
        bbiOlum.ItemClick += bbiOlum_ItemClick;
        bbiAdres.Caption = "Adres Değişikliği";
        bbiAdres.Id = 10;
        bbiAdres.Name = "bbiAdres";
        bbiAdres.ItemClick += bbiAdres_ItemClick;
        //
        // Raporlar sayfası düğmeleri
        //
        bbiNko.Caption = "Nüfus Kayıt Örneği";
        bbiNko.Id = 11;
        bbiNko.Name = "bbiNko";
        bbiNko.ItemClick += bbiNko_ItemClick;
        bbiAko.Caption = "Aile Kayıt Örneği";
        bbiAko.Id = 12;
        bbiAko.Name = "bbiAko";
        bbiAko.ItemClick += bbiAko_ItemClick;
        bbiIstatistik.Caption = "İstatistikler";
        bbiIstatistik.Id = 13;
        bbiIstatistik.Name = "bbiIstatistik";
        bbiIstatistik.ItemClick += bbiIstatistik_ItemClick;
        bbiGunluk.Caption = "İşlem Günlüğü";
        bbiGunluk.Id = 14;
        bbiGunluk.Name = "bbiGunluk";
        bbiGunluk.ItemClick += bbiGunluk_ItemClick;
        //
        // Sistem sayfası düğmeleri
        //
        bbiSifirla.Caption = "Veriyi Sıfırla";
        bbiSifirla.Id = 15;
        bbiSifirla.Name = "bbiSifirla";
        bbiSifirla.ItemClick += bbiSifirla_ItemClick;
        bbiDisaAktar.Caption = "CSV'ye Dışa Aktar";
        bbiDisaAktar.Id = 20;
        bbiDisaAktar.Name = "bbiDisaAktar";
        bbiDisaAktar.ItemClick += bbiDisaAktar_ItemClick;
        bbiCikis.Caption = "Çıkış";
        bbiCikis.Id = 16;
        bbiCikis.Name = "bbiCikis";
        bbiCikis.ItemClick += bbiCikis_ItemClick;
        //
        // Durum çubuğu öğeleri
        //
        bsiNufus.Id = 17;
        bsiNufus.Name = "bsiNufus";
        bsiPersonel.Id = 18;
        bsiPersonel.Name = "bsiPersonel";
        bsiSonIslem.Id = 19;
        bsiSonIslem.Name = "bsiSonIslem";
        bsiSunucu.Id = 21;
        bsiSunucu.Name = "bsiSunucu";
        //
        // Sayfalar ve gruplar
        //
        rpVatandas.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgKayit, rpgArama, rpgGorunum });
        rpVatandas.Name = "rpVatandas";
        rpVatandas.Text = "Vatandaş";
        rpgKayit.ItemLinks.Add(bbiYeni);
        rpgKayit.ItemLinks.Add(bbiKart);
        rpgKayit.ItemLinks.Add(bbiDuzenle);
        rpgKayit.ItemLinks.Add(bbiSil);
        rpgKayit.Name = "rpgKayit";
        rpgKayit.Text = "Kayıt";
        rpgArama.ItemLinks.Add(bbiAkilliArama);
        rpgArama.ItemLinks.Add(bbiAramaTemizle);
        rpgArama.Name = "rpgArama";
        rpgArama.Text = "Yapay Zekâ";
        rpgGorunum.ItemLinks.Add(bciVefat);
        rpgGorunum.Name = "rpgGorunum";
        rpgGorunum.Text = "Görünüm";
        rpIslemler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgOlaylar });
        rpIslemler.Name = "rpIslemler";
        rpIslemler.Text = "İşlemler";
        rpgOlaylar.ItemLinks.Add(bbiDogum);
        rpgOlaylar.ItemLinks.Add(bbiEvlilik);
        rpgOlaylar.ItemLinks.Add(bbiBosanma);
        rpgOlaylar.ItemLinks.Add(bbiOlum);
        rpgOlaylar.ItemLinks.Add(bbiAdres);
        rpgOlaylar.Name = "rpgOlaylar";
        rpgOlaylar.Text = "Nüfus Olayları";
        rpRaporlar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgBelgeler, rpgAnaliz });
        rpRaporlar.Name = "rpRaporlar";
        rpRaporlar.Text = "Raporlar";
        rpgBelgeler.ItemLinks.Add(bbiNko);
        rpgBelgeler.ItemLinks.Add(bbiAko);
        rpgBelgeler.Name = "rpgBelgeler";
        rpgBelgeler.Text = "Belgeler";
        rpgAnaliz.ItemLinks.Add(bbiIstatistik);
        rpgAnaliz.ItemLinks.Add(bbiGunluk);
        rpgAnaliz.Name = "rpgAnaliz";
        rpgAnaliz.Text = "Analiz";
        rpSistem.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgSistem });
        rpSistem.Name = "rpSistem";
        rpSistem.Text = "Sistem";
        rpgSistem.ItemLinks.Add(bbiDisaAktar);
        rpgSistem.ItemLinks.Add(bbiSifirla);
        rpgSistem.ItemLinks.Add(bbiCikis);
        rpgSistem.Name = "rpgSistem";
        rpgSistem.Text = "Sistem";
        //
        // statusBar
        //
        statusBar.ItemLinks.Add(bsiNufus);
        statusBar.ItemLinks.Add(bsiPersonel);
        statusBar.ItemLinks.Add(bsiSonIslem);
        statusBar.ItemLinks.Add(bsiSunucu);
        statusBar.Name = "statusBar";
        statusBar.Ribbon = ribbon;
        //
        // gridVatandaslar
        //
        gridVatandaslar.Dock = DockStyle.Fill;
        gridVatandaslar.MainView = gridViewVatandaslar;
        gridVatandaslar.MenuManager = ribbon;
        gridVatandaslar.Name = "gridVatandaslar";
        gridVatandaslar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewVatandaslar });
        //
        // gridViewVatandaslar
        //
        gridViewVatandaslar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            colTc, colAd, colSoyad, colCinsiyet, colDogum, colYas, colMedeniHal, colIl, colIlce, colDurum });
        gridViewVatandaslar.GridControl = gridVatandaslar;
        gridViewVatandaslar.Name = "gridViewVatandaslar";
        gridViewVatandaslar.OptionsBehavior.Editable = false;
        gridViewVatandaslar.OptionsFind.AlwaysVisible = true;
        gridViewVatandaslar.OptionsFind.FindNullPrompt = "Ad, soyad veya T.C. ile arayın...";
        gridViewVatandaslar.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridViewVatandaslar.OptionsView.ShowGroupPanel = true;
        gridViewVatandaslar.OptionsView.ShowAutoFilterRow = false;
        gridViewVatandaslar.DoubleClick += gridViewVatandaslar_DoubleClick;
        gridViewVatandaslar.RowStyle += gridViewVatandaslar_RowStyle;
        //
        // Sütunlar
        //
        colTc.Caption = "T.C. Kimlik No";
        colTc.FieldName = "Tc";
        colTc.Name = "colTc";
        colTc.Visible = true;
        colTc.VisibleIndex = 0;
        colTc.Width = 120;
        colAd.Caption = "Adı";
        colAd.FieldName = "Ad";
        colAd.Name = "colAd";
        colAd.Visible = true;
        colAd.VisibleIndex = 1;
        colAd.Width = 120;
        colSoyad.Caption = "Soyadı";
        colSoyad.FieldName = "Soyad";
        colSoyad.Name = "colSoyad";
        colSoyad.Visible = true;
        colSoyad.VisibleIndex = 2;
        colSoyad.Width = 120;
        colCinsiyet.Caption = "Cinsiyet";
        colCinsiyet.FieldName = "Cinsiyet";
        colCinsiyet.Name = "colCinsiyet";
        colCinsiyet.Visible = true;
        colCinsiyet.VisibleIndex = 3;
        colCinsiyet.Width = 70;
        colDogum.Caption = "Doğum Tarihi";
        colDogum.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDogum.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDogum.FieldName = "DogumTarihi";
        colDogum.Name = "colDogum";
        colDogum.Visible = true;
        colDogum.VisibleIndex = 4;
        colDogum.Width = 95;
        colYas.Caption = "Yaş";
        colYas.FieldName = "Yas";
        colYas.Name = "colYas";
        colYas.Visible = true;
        colYas.VisibleIndex = 5;
        colYas.Width = 45;
        colMedeniHal.Caption = "Medeni Hal";
        colMedeniHal.FieldName = "MedeniHal";
        colMedeniHal.Name = "colMedeniHal";
        colMedeniHal.Visible = true;
        colMedeniHal.VisibleIndex = 6;
        colMedeniHal.Width = 80;
        colIl.Caption = "İl";
        colIl.FieldName = "Il";
        colIl.Name = "colIl";
        colIl.Visible = true;
        colIl.VisibleIndex = 7;
        colIl.Width = 90;
        colIlce.Caption = "İlçe";
        colIlce.FieldName = "Ilce";
        colIlce.Name = "colIlce";
        colIlce.Visible = true;
        colIlce.VisibleIndex = 8;
        colIlce.Width = 90;
        colDurum.Caption = "Durum";
        colDurum.FieldName = "Durum";
        colDurum.Name = "colDurum";
        colDurum.Visible = true;
        colDurum.VisibleIndex = 9;
        colDurum.Width = 110;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 720);
        Controls.Add(gridVatandaslar);
        Controls.Add(statusBar);
        Controls.Add(ribbon);
        MinimumSize = new Size(900, 560);
        Name = "AnaForm";
        Ribbon = ribbon;
        StartPosition = FormStartPosition.CenterScreen;
        StatusBar = statusBar;
        Text = "Nüfus Kayıt Sistemi (Demo)";
        WindowState = FormWindowState.Maximized;
        FormClosing += AnaForm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridVatandaslar).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewVatandaslar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
    private DevExpress.XtraBars.BarButtonItem bbiYeni;
    private DevExpress.XtraBars.BarButtonItem bbiKart;
    private DevExpress.XtraBars.BarButtonItem bbiAkilliArama;
    private DevExpress.XtraBars.BarButtonItem bbiAramaTemizle;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgArama;
    private DevExpress.XtraBars.BarButtonItem bbiDuzenle;
    private DevExpress.XtraBars.BarButtonItem bbiSil;
    private DevExpress.XtraBars.BarCheckItem bciVefat;
    private DevExpress.XtraBars.BarButtonItem bbiDogum;
    private DevExpress.XtraBars.BarButtonItem bbiEvlilik;
    private DevExpress.XtraBars.BarButtonItem bbiBosanma;
    private DevExpress.XtraBars.BarButtonItem bbiOlum;
    private DevExpress.XtraBars.BarButtonItem bbiAdres;
    private DevExpress.XtraBars.BarButtonItem bbiNko;
    private DevExpress.XtraBars.BarButtonItem bbiAko;
    private DevExpress.XtraBars.BarButtonItem bbiIstatistik;
    private DevExpress.XtraBars.BarButtonItem bbiGunluk;
    private DevExpress.XtraBars.BarButtonItem bbiSifirla;
    private DevExpress.XtraBars.BarButtonItem bbiCikis;
    private DevExpress.XtraBars.BarStaticItem bsiNufus;
    private DevExpress.XtraBars.BarStaticItem bsiPersonel;
    private DevExpress.XtraBars.BarStaticItem bsiSonIslem;
    private DevExpress.XtraBars.BarStaticItem bsiSunucu;
    private DevExpress.XtraBars.BarButtonItem bbiDisaAktar;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpVatandas;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgKayit;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpIslemler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgOlaylar;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpRaporlar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgBelgeler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgAnaliz;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpSistem;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgSistem;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar statusBar;
    private DevExpress.XtraGrid.GridControl gridVatandaslar;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewVatandaslar;
    private DevExpress.XtraGrid.Columns.GridColumn colTc;
    private DevExpress.XtraGrid.Columns.GridColumn colAd;
    private DevExpress.XtraGrid.Columns.GridColumn colSoyad;
    private DevExpress.XtraGrid.Columns.GridColumn colCinsiyet;
    private DevExpress.XtraGrid.Columns.GridColumn colDogum;
    private DevExpress.XtraGrid.Columns.GridColumn colYas;
    private DevExpress.XtraGrid.Columns.GridColumn colMedeniHal;
    private DevExpress.XtraGrid.Columns.GridColumn colIl;
    private DevExpress.XtraGrid.Columns.GridColumn colIlce;
    private DevExpress.XtraGrid.Columns.GridColumn colDurum;
}
