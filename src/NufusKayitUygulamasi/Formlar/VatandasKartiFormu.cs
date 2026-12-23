using DevExpress.XtraEditors;
using Nufus;
using Nufus.Belgeler;
using Nufus.Modeller;
using NufusKayitUygulamasi.Raporlar;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// Bir vatandaşın tüm bilgileri: kimlik, adres, aile, hane ve işlem geçmişi.
/// Aile/hane listesinde bir kişiye çift tıklanınca o kişinin kartı açılır.
/// </summary>
public partial class VatandasKartiFormu : XtraForm
{
    private readonly Vatandas v;

    public VatandasKartiFormu(Vatandas vatandas)
    {
        InitializeComponent();
        v = vatandas;
        Doldur();
    }

    private void Doldur()
    {
        NufusMudurlugu m = Oturum.Mudurluk;
        Text = $"Vatandaş Kartı — {v.TamAd()}";
        lblBaslik.Text = v.TamAd();
        string durum = v.YasiyorMu ? "Sağ" : $"Vefat: {v.OlumTarihi:dd.MM.yyyy}";
        lblAlt.Text = $"T.C. {v.Tc}    •    {EnumMetinleri.Metin(v.Cinsiyet)}    •    {v.YasHesapla()} yaş    •    {durum}";
        lblAlt.Appearance.ForeColor = v.YasiyorMu ? Color.DimGray : Color.Firebrick;

        // Kimlik
        var kimlik = new List<BilgiSatiri>
        {
            new("T.C. Kimlik No", v.Tc.Deger),
            new("Adı", v.Ad),
            new("Soyadı", v.Soyad),
            new("Önceki Soyadı", v.KizlikSoyadi),
            new("Cinsiyeti", EnumMetinleri.Metin(v.Cinsiyet)),
            new("Doğum Tarihi", v.DogumTarihi.ToString("dd.MM.yyyy")),
            new("Doğum Yeri", v.DogumYeri),
            new("Yaşı", v.YasHesapla().ToString()),
            new("Medeni Hali", EnumMetinleri.Metin(v.MedeniHal)),
            new("Kan Grubu", EnumMetinleri.Metin(v.KanGrubu)),
            new("Meslek", v.Meslek),
            new("Telefon", v.Telefon),
            new("E-posta", v.Eposta),
            new("Durumu", v.YasiyorMu ? "Sağ" : "Ölüm"),
            new("Ölüm Tarihi", v.OlumTarihi?.ToString("dd.MM.yyyy")),
        };
        foreach (string uyari in v.Dogrula())
            kimlik.Add(new BilgiSatiri("⚠ Tutarsızlık", uyari));
        GridYardimcisi.Doldur(gridKimlik, viewKimlik, kimlik);

        // Adres
        Hane hane = m.HaneGetir(v);
        var adres = new List<BilgiSatiri>
        {
            new("İl", v.Adres.Il),
            new("İlçe", v.Adres.Ilce),
            new("Mahalle", v.Adres.Mahalle),
            new("Sokak / No", v.Adres.Detay),
            new("Açık Adres", v.Adres.ToString()),
            new("Hanedeki Kişi Sayısı", hane.Uyeler.Count.ToString()),
        };
        GridYardimcisi.Doldur(gridAdres, viewAdres, adres);

        // Aile
        var aile = new List<VatandasSatiri>();
        Vatandas? anne = m.Anne(v), baba = m.Baba(v), es = m.Es(v);
        if (anne != null) aile.Add(new VatandasSatiri(anne, "Annesi"));
        if (baba != null) aile.Add(new VatandasSatiri(baba, "Babası"));
        if (es != null) aile.Add(new VatandasSatiri(es, "Eşi"));
        foreach (Vatandas c in m.Cocuklar(v))
            aile.Add(new VatandasSatiri(c, c.Cinsiyet == Cinsiyet.Erkek ? "Oğlu" : "Kızı"));
        foreach (Vatandas k in m.Kardesler(v))
            aile.Add(new VatandasSatiri(k, "Kardeşi"));
        GridYardimcisi.Doldur(gridAile, viewAile, aile);
        tabAile.Text = $"Aile ({aile.Count})";

        // Hane
        GridYardimcisi.Doldur(gridHane, viewHane, hane.Uyeler.Select(x => new VatandasSatiri(x)).ToList(),
                              nameof(VatandasSatiri.Yakinlik));
        tabHane.Text = $"Hane ({hane.Uyeler.Count})";

        // İşlem geçmişi (en yeni üstte)
        var islemler = m.KisiIslemleri(v.Tc.Deger).Select(k => new IslemSatiri(k)).ToList();
        islemler.Reverse();
        GridYardimcisi.Doldur(gridIslem, viewIslem, islemler);
        tabIslem.Text = $"İşlem Geçmişi ({islemler.Count})";

        btnDuzenle.Enabled = v.YasiyorMu;
    }

    private void KartAc(VatandasSatiri? satir)
    {
        if (satir == null) return;
        using var kart = new VatandasKartiFormu(satir.Vatandas);
        kart.ShowDialog(this);
        Doldur();   // açılan kartta değişiklik yapılmış olabilir
    }

    private void viewAile_DoubleClick(object? sender, EventArgs e)
    {
        if (GridYardimcisi.SatiraTiklandi(gridAile, viewAile))
            KartAc(GridYardimcisi.OdakliSatir<VatandasSatiri>(viewAile));
    }

    private void viewHane_DoubleClick(object? sender, EventArgs e)
    {
        if (GridYardimcisi.SatiraTiklandi(gridHane, viewHane))
        {
            VatandasSatiri? s = GridYardimcisi.OdakliSatir<VatandasSatiri>(viewHane);
            if (s != null && !ReferenceEquals(s.Vatandas, v)) KartAc(s);
        }
    }

    private void btnNko_Click(object? sender, EventArgs e) =>
        BelgeGoster(new NufusKayitOrnegi(v, Oturum.Mudurluk));

    private void btnAko_Click(object? sender, EventArgs e) =>
        BelgeGoster(new AileKayitOrnegi(v, Oturum.Mudurluk));

    private void BelgeGoster(Belge belge)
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

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        using var form = new VatandasFormu(v);
        if (form.ShowDialog(this) == DialogResult.OK)
            Doldur();
    }
}
