using System.IO;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Nufus;
using Nufus.AkilliArama;
using Nufus.Belgeler;
using Nufus.Hatalar;
using Nufus.Islemler;
using Nufus.Modeller;
using Nufus.Veri;
using NufusKayitUygulamasi.Raporlar;
using IslemKaydi = Nufus.Islemler.Kayit;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// Ana pencere: Ribbon menü, vatandaş listesi (GridControl) ve durum çubuğu.
/// Hafta 10: müdürlüğün IslemYapildi / VatandasEklendi olaylarına abone olur; her işlemden sonra
/// liste yenilenir ve veriler dosyaya kaydedilir.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private IslemKaydi? sonIslem;
    private AramaFiltresi? akilliFiltre;

    public AnaForm()
    {
        InitializeComponent();
        IkonlariYukle();
        OlaylariBagla();
        YetkiAyarla();
        ListeyiYenile();
    }

    private NufusMudurlugu M => Oturum.Mudurluk;

    // =================== Olaylar ===================

    private void OlaylariBagla()
    {
        M.IslemYapildi += Mudurluk_IslemYapildi;
        M.VatandasEklendi += Mudurluk_VatandasEklendi;
    }

    private void OlaylariCoz()
    {
        M.IslemYapildi -= Mudurluk_IslemYapildi;
        M.VatandasEklendi -= Mudurluk_VatandasEklendi;
    }

    // Olay işleyicileri hata fırlatmaz: işlem zaten tamamlanmıştır; hata yalnızca gösterilir.
    // (Fırlatsaydı form açık kalır, kullanıcı Kaydet'e tekrar basıp işlemi iki kez yapabilirdi.)
    private void Mudurluk_IslemYapildi(IslemKaydi kayit)
    {
        sonIslem = kayit;
        try
        {
            Oturum.Gunluk.Bilgi($"{kayit.TurMetni}: {kayit.Aciklama} [{kayit.Personel}]");
            Oturum.Kaydet();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        try
        {
            ListeyiYenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void Mudurluk_VatandasEklendi(Vatandas v)
    {
        try
        {
            Oturum.Gunluk.Bilgi($"Yeni kişi kaydı: {v.TamAd()} ({v.Tc})");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    // =================== Liste ve durum ===================

    private void ListeyiYenile(Vatandas? odaklanacak = null)
    {
        string? odakTc = odaklanacak?.Tc.Deger ?? Secili()?.Tc.Deger;
        bool vefatlar = bciVefat.Checked;

        var satirlar = new List<VatandasSatiri>();
        foreach (Vatandas v in M.Vatandaslar)
            if (akilliFiltre?.Uyuyor(v, vefatlar) ?? (vefatlar || v.YasiyorMu))
                satirlar.Add(new VatandasSatiri(v));

        gridVatandaslar.DataSource = satirlar;
        gridViewVatandaslar.OptionsView.ShowViewCaption = akilliFiltre != null;
        if (akilliFiltre != null)
            gridViewVatandaslar.ViewCaption = $"Akıllı Arama — {akilliFiltre.Ozet()} — {satirlar.Count:N0} kişi"
                + (akilliFiltre.Anlasilmayan == null ? "" : $"   (uygulanamayan: {akilliFiltre.Anlasilmayan})");
        bbiAramaTemizle.Enabled = akilliFiltre != null;
        if (odakTc != null)
        {
            int satir = gridViewVatandaslar.LocateByValue(nameof(VatandasSatiri.Tc), odakTc);
            if (satir != DevExpress.XtraGrid.GridControl.InvalidRowHandle)
                gridViewVatandaslar.FocusedRowHandle = satir;
        }
        DurumuYaz();
    }

    private void DurumuYaz()
    {
        int yasayan = M.Vatandaslar.Count(v => v.YasiyorMu);
        bsiNufus.Caption = $"Kayıtlı kişi: {M.VatandasSayisi:N0}   •   Yaşayan: {yasayan:N0}";
        Personel p = Oturum.Yapan;
        bsiPersonel.Caption = $"Oturum: {p.TamAd()} ({p.Tanim()})";
        bsiSonIslem.Caption = sonIslem == null
            ? "Henüz işlem yapılmadı"
            : $"Son işlem: {sonIslem.TurMetni} — {sonIslem.Tarih:HH:mm}";
        bsiSunucu.Caption = Oturum.Depo is SqlVeriDeposu s ? $"Sunucu: {s.Sunucu} / {s.Veritabani}" : "";
    }

    private void YetkiAyarla()
    {
        bool mudur = Oturum.Yapan.Yetki == Yetki.Mudur;
        bbiSil.Enabled = mudur;
        bbiSifirla.Enabled = mudur;
        if (!mudur)
        {
            bbiSil.Hint = "Kayıt silme yalnızca müdür yetkisiyle yapılabilir.";
            bbiSifirla.Hint = "Veriyi sıfırlama yalnızca müdür yetkisiyle yapılabilir.";
        }
        Text = $"{Sabitler.SistemAdi} — {Oturum.Yapan.TamAd()}";
    }

    private Vatandas? Secili() => GridYardimcisi.OdakliSatir<VatandasSatiri>(gridViewVatandaslar)?.Vatandas;

    private Vatandas? SeciliyiIste()
    {
        Vatandas? v = Secili();
        if (v == null) Mesaj.Uyari("Önce listeden bir kişi seçin.");
        return v;
    }

    // =================== Vatandaş sayfası ===================

    private void bbiYeni_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new VatandasFormu();
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.Sonuc);
    }

    private void KartAc()
    {
        Vatandas? v = SeciliyiIste();
        if (v == null) return;
        using var kart = new VatandasKartiFormu(v);
        kart.ShowDialog(this);
        ListeyiYenile(v);
    }

    private void bbiKart_ItemClick(object sender, ItemClickEventArgs e) => KartAc();

    private void bbiDuzenle_ItemClick(object sender, ItemClickEventArgs e)
    {
        Vatandas? v = SeciliyiIste();
        if (v == null) return;
        if (!v.YasiyorMu)
        {
            Mesaj.Uyari("Vefat etmiş kişinin kaydı düzenlenemez.");
            return;
        }
        using var form = new VatandasFormu(v);
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(v);
    }

    private void bbiSil_ItemClick(object sender, ItemClickEventArgs e)
    {
        Vatandas? v = SeciliyiIste();
        if (v == null) return;
        if (!Mesaj.Onay($"{v.TamAd()} ({v.Tc}) kaydı kalıcı olarak silinecek.\n" +
                        "Bu işlem yalnızca hatalı açılmış kayıtlar içindir ve geri alınamaz. Devam edilsin mi?", "Kayıt Silme"))
            return;
        try
        {
            M.Sil(v.Tc.Deger, Oturum.Yapan);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void bbiAkilliArama_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new AkilliAramaFormu();
        if (form.ShowDialog(this) == DialogResult.OK)
            AkilliFiltreUygula(form.Sonuc);
    }

    private void bbiAramaTemizle_ItemClick(object sender, ItemClickEventArgs e) => AkilliFiltreUygula(null);

    internal void AkilliFiltreUygula(AramaFiltresi? filtre)
    {
        akilliFiltre = filtre;
        gridViewVatandaslar.FindFilterText = "";   // önceki metin araması sonuçları gizlemesin
        ListeyiYenile();
    }

    private void bciVefat_CheckedChanged(object sender, ItemClickEventArgs e) => ListeyiYenile();

    private void gridViewVatandaslar_DoubleClick(object? sender, EventArgs e)
    {
        if (GridYardimcisi.SatiraTiklandi(gridVatandaslar, gridViewVatandaslar))
            KartAc();
    }

    private void gridViewVatandaslar_RowStyle(object? sender, RowStyleEventArgs e)
    {
        // Vefat etmiş kişiler gri gösterilir.
        if (gridViewVatandaslar.GetRow(e.RowHandle) is VatandasSatiri s && !s.Vatandas.YasiyorMu)
            e.Appearance.ForeColor = Color.Gray;
    }

    // =================== İşlemler sayfası ===================

    private void bbiDogum_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new DogumFormu(Secili());
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.Sonuc);
    }

    private void bbiEvlilik_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new EvlilikFormu(Secili());
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.Sonuc);
    }

    private void bbiBosanma_ItemClick(object sender, ItemClickEventArgs e)
    {
        string? giris = XtraInputBox.Show("Boşanacak kişilerden birinin T.C. kimlik numarası:", "Boşanma",
                                          Secili()?.Tc.Deger ?? "");
        if (string.IsNullOrWhiteSpace(giris)) return;

        Vatandas? v = M.Bul(giris.Trim());
        if (v == null)
        {
            Mesaj.Uyari($"{giris.Trim()} T.C. kimlik numaralı kayıt bulunamadı.");
            return;
        }
        Vatandas? es = v.MedeniHal == MedeniHal.Evli ? M.Es(v) : null;
        if (es == null)
        {
            Mesaj.Uyari($"{v.TamAd()} evli değil.");
            return;
        }
        if (!Mesaj.Onay($"{v.TamAd()} ile {es.TamAd()} için bugünün tarihiyle boşanma kaydı yapılacak.\nOnaylıyor musunuz?", "Boşanma"))
            return;
        try
        {
            M.IslemYap(new BosanmaIslemi(v.Tc.Deger, DateTime.Today), Oturum.Yapan);
            ListeyiYenile(v);
            Mesaj.Bilgi("Boşanma kaydı yapıldı. Kadın evlilik öncesi soyadına döndü.", "Boşanma");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void bbiOlum_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new OlumFormu(Secili());
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.Sonuc);
    }

    private void bbiAdres_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new AdresFormu(Secili());
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.Sonuc);
    }

    // =================== Raporlar sayfası ===================

    private void bbiNko_ItemClick(object sender, ItemClickEventArgs e)
    {
        Vatandas? v = SeciliyiIste();
        if (v != null) BelgeGoster(new NufusKayitOrnegi(v, M), v);
    }

    private void bbiAko_ItemClick(object sender, ItemClickEventArgs e)
    {
        Vatandas? v = SeciliyiIste();
        if (v != null) BelgeGoster(new AileKayitOrnegi(v, M), v);
    }

    private void BelgeGoster(Belge belge, Vatandas v)
    {
        try
        {
            Oturum.Gunluk.Bilgi($"{belge.Baslik} düzenlendi: {v.Tc} ({belge.BelgeNo}) — {Oturum.Yapan.KullaniciAdi}");
            BelgeRaporu.Goster(belge);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void bbiIstatistik_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new IstatistikFormu();
        form.ShowDialog(this);
    }

    private void bbiGunluk_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new IslemGunluguFormu();
        form.ShowDialog(this);
    }

    // =================== Sistem sayfası ===================

    private void bbiSifirla_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (!Mesaj.Onay("Tüm kayıtlar ve işlem geçmişi silinecek, sahte veri yeniden üretilecek.\n" +
                        "Bu işlem geri alınamaz. Devam edilsin mi?", "Veriyi Sıfırla"))
            return;
        try
        {
            OlaylariCoz();
            Oturum.MudurlukDegistir(new SahteVeriUretici(2026).Uret());
            Oturum.Kaydet();
            Oturum.Gunluk.Uyari($"Veriler sıfırlandı ve sahte veri yeniden üretildi [{Oturum.Yapan.KullaniciAdi}].");
            sonIslem = null;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            OlaylariBagla();
            ListeyiYenile();
        }
    }

    /// <summary>Hafta 11: tüm veriyi kullanıcının seçtiği klasöre CSV dosyaları olarak yazar (başka programda açmak için; şifre özetleri yazılmaz).</summary>
    private void bbiDisaAktar_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "CSV dosyalarının yazılacağı klasörü seçin",
            UseDescriptionForTitle = true
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            CsvDisaAktar(dlg.SelectedPath);
    }

    internal void CsvDisaAktar(string klasor)
    {
        try
        {
            new CsvVeriDeposu(klasor).DisaAktar(M);
            Oturum.Gunluk.Bilgi($"Veriler CSV olarak dışa aktarıldı: {klasor} [{Oturum.Yapan.KullaniciAdi}]");
            Mesaj.Bilgi($"{M.VatandasSayisi:N0} vatandaş, {M.Personeller.Count} personel ve {M.IslemKayitlari.Count} işlem kaydı " +
                        $"CSV olarak aktarıldı:\n{klasor}", "CSV'ye Dışa Aktar");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Mesaj.Hata(ex);
        }
    }

    private void bbiCikis_ItemClick(object sender, ItemClickEventArgs e) => Close();

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing &&
            !Mesaj.Onay("Programdan çıkmak istiyor musunuz?", "Çıkış"))
        {
            e.Cancel = true;
            return;
        }
        try
        {
            Oturum.Kaydet();
            Oturum.Gunluk.Bilgi($"{Oturum.Yapan.KullaniciAdi} oturumu kapattı.");
        }
        catch (VeritabaniHatasi ex)
        {
            // Kaydedilemeyen değişiklikler yalnız bellekte; kapanırsa kaybolur. Kullanıcıya sorulur.
            Oturum.Gunluk.Hata("Kapanışta kayıt yapılamadı: " + ex.Message);
            if (!Mesaj.Onay("Veriler veritabanına kaydedilemedi:\n" + ex.Message + "\n\n" +
                            "Çıkarsanız son kayıttan sonra yapılan işlemler kaybolur. Yine de çıkılsın mı?", "Kaydedilemedi"))
                e.Cancel = true;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
