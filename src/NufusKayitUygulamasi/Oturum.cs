using Nufus;
using Nufus.AkilliArama;
using Nufus.Gunluk;
using Nufus.Modeller;
using Nufus.Veri;

namespace NufusKayitUygulamasi;

/// <summary>
/// Uygulama boyunca paylaşılan durum: müdürlük, veri deposu, günlük ve oturum açan personel.
/// Hafta 5: static üyeler — tüm formlar aynı nesneye erişir.
/// </summary>
public static class Oturum
{
    private static NufusMudurlugu? mudurluk;
    private static IVeriDeposu? depo;
    private static Gunlukcu? gunluk;

    public static NufusMudurlugu Mudurluk => mudurluk ?? throw new InvalidOperationException("Oturum başlatılmadı.");
    public static IVeriDeposu Depo => depo ?? throw new InvalidOperationException("Oturum başlatılmadı.");
    public static Gunlukcu Gunluk => gunluk ?? throw new InvalidOperationException("Oturum başlatılmadı.");

    /// <summary>Giriş yapan personel (giriş formundan sonra dolu).</summary>
    public static Personel? Personel { get; set; }

    public static Personel Yapan => Personel ?? throw new InvalidOperationException("Giriş yapılmadı.");

    /// <summary>Bağlanılan sunucu ayarları (giriş ekranında ve durum çubuğunda gösterilir).</summary>
    public static Ayarlar Ayarlar { get; set; } = new Ayarlar();

    private static IAramaCevirici? aramaCevirici;

    /// <summary>Akıllı Arama'nın yapay zekâ bağlantısı; ilk kullanımda oluşturulur (otomatik kontrolde sahtesi verilir).</summary>
    public static IAramaCevirici AramaCevirici
    {
        get => aramaCevirici ??= new GeminiAramaCevirici();
        set => aramaCevirici = value;
    }

    public static void Baslat(NufusMudurlugu m, IVeriDeposu d, Gunlukcu g)
    {
        mudurluk = m;
        depo = d;
        gunluk = g;
    }

    /// <summary>Veriyi sıfırlarken yeni müdürlük nesnesine geçer; aynı kullanıcı adıyla oturum sürer.</summary>
    public static void MudurlukDegistir(NufusMudurlugu yeni)
    {
        string? kullanici = Personel?.KullaniciAdi;
        mudurluk = yeni;
        Personel = null;
        foreach (Personel p in yeni.Personeller)
            if (p.KullaniciAdi == kullanici)
                Personel = p;
    }

    public static void Kaydet()
    {
        Depo.Kaydet(Mudurluk);
    }
}
