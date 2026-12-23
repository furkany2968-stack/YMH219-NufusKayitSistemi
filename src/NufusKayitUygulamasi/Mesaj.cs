using DevExpress.XtraEditors;
using Nufus;
using Nufus.Hatalar;

namespace NufusKayitUygulamasi;

/// <summary>
/// Hafta 12: MessageBox ve DialogResult kullanımı (DevExpress XtraMessageBox ile).
/// Hafta 10: kendi istisnalarımız (NufusHatasi) kullanıcıya açıklamasıyla gösterilir;
/// beklenmeyen istisnalar ayrıca sistem günlüğüne yazılır.
/// </summary>
public static class Mesaj
{
#if HATA_AYIKLAMA
    /// <summary>Otomatik kontrolde doluysa mesajlar gösterilmez, buraya yazılır (pencere beklemesin diye).</summary>
    internal static List<string>? Yakalanan;
    /// <summary>Otomatik kontrolde Onay sorularına verilecek cevap.</summary>
    internal static bool OnayCevabi = true;
#endif

    private static DialogResult Goster(string metin, string baslik, MessageBoxButtons dugmeler, MessageBoxIcon simge)
    {
#if HATA_AYIKLAMA
        if (Yakalanan != null)
        {
            Yakalanan.Add($"[{simge}] {baslik}: {metin}");
            return dugmeler == MessageBoxButtons.YesNo ? (OnayCevabi ? DialogResult.Yes : DialogResult.No) : DialogResult.OK;
        }
#endif
        return XtraMessageBox.Show(metin, baslik, dugmeler, simge);
    }

    public static void Bilgi(string metin, string baslik = "Bilgi") =>
        Goster(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin, string baslik = "Uyarı") =>
        Goster(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(string metin, string baslik = "Onay") =>
        Goster(metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Hata(Exception ex)
    {
        // Kayıt hatası: işlem bellekte yapılmıştır, yalnız veritabanına yazılamamıştır.
        // "İşlem yapılamadı" denirse kullanıcı işlemi tekrarlar ve kayıt iki kez oluşur.
        if (ex is VeritabaniHatasi)
        {
            Goster(ex.Message + "\n\nYapılan işlem programda geçerlidir; sunucu düzelince bir sonraki kayıtta veritabanına yazılacak. " +
                   "Aynı işlemi tekrarlamayın.", "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (ex is NufusHatasi)
        {
            Goster(ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try { Oturum.Gunluk.Hata($"{ex.GetType().Name}: {ex.Message}"); }
        catch (InvalidOperationException) { /* oturum henüz başlamadıysa günlük yok */ }

        Goster("Beklenmeyen bir hata oluştu:\n" + ex.Message, Sabitler.SistemAdi,
               MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
