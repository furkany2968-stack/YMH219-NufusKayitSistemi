using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Nufus;
using Nufus.Gunluk;
using Nufus.Hatalar;
using Nufus.Veri;
using NufusKayitUygulamasi.Formlar;

namespace NufusKayitUygulamasi;

/// <summary>
/// Hafta 1: programın giriş noktası (Main).
/// Hafta 12: Windows Forms uygulamasının başlatılması; önce giriş formu, başarılıysa ana form.
/// Veriler SQL Server'dadır (ayarlar.json); sunucuya bağlanılamazsa Sunucu Ayarları penceresi açılır.
/// </summary>
static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.SetDPIAware();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        DevExpress.XtraGrid.Localization.GridLocalizer.Active = new TurkceGridMetinleri();

        // Veri klasörü: sistem.log ve (varsa) eski sürümden kalan CSV dosyaları.
        string veriKlasoru = Path.Combine(AppContext.BaseDirectory, "Veri");
        Ayarlar ayarlar = Ayarlar.Yukle(Ayarlar.VarsayilanYol);
        bool otomatikKontrol = false;
#if HATA_AYIKLAMA
        // Otomatik kontrol işlem de yapar; gerçek veriye dokunmasın diye kendi geçici veritabanında taze veriyle çalışır.
        otomatikKontrol = args.Length == 2 && args[0] == "--otomatik-kontrol";
        if (otomatikKontrol)
        {
            veriKlasoru = Path.Combine(args[1], "Veri");
            if (Directory.Exists(veriKlasoru)) Directory.Delete(veriKlasoru, true);
            // Sabit ad: ekran görüntülerinde okunaklı görünsün. Önceki çalıştırmadan kaldıysa silinip taze başlanır.
            ayarlar = new Ayarlar { Sunucu = ayarlar.Sunucu, Veritabani = "NufusKontrol" };
            try { new SqlVeriDeposu(ayarlar.Sunucu, ayarlar.Veritabani).VeritabaniniSil(); }
            catch (Exception) { /* sunucuya ulaşılamıyorsa aşağıdaki hazırlık hatayı bildirir */ }
        }
#endif
        var gunluk = new Gunlukcu(veriKlasoru);

        // Beklenmeyen hatalar programı sessizce kapatmasın; kullanıcıya gösterilip günlüğe yazılsın.
        Application.ThreadException += (s, e) => Mesaj.Hata(e.Exception);

        while (true)
        {
            SqlVeriDeposu? depo = VeritabaniniHazirla(ref ayarlar, veriKlasoru, gunluk, !otomatikKontrol, out NufusMudurlugu? m);
            if (depo == null || m == null)
                return 1;
            Oturum.Ayarlar = ayarlar;
            Oturum.Baslat(m, depo, gunluk);

#if HATA_AYIKLAMA
            // Geliştirici kontrolü: tüm formları açıp görüntülerini kaydeder (yalnızca Debug derlemesi).
            if (otomatikKontrol)
            {
                try { return OtomatikKontrol.Calistir(args[1]); }
                finally { depo.VeritabaniniSil(); }
            }
#endif
            DialogResult sonuc;
            using (var giris = new GirisFormu())
                sonuc = giris.ShowDialog();
            if (sonuc == DialogResult.Retry)
            {
                ayarlar = Oturum.Ayarlar;   // sunucu ayarı değişti: yeni sunucuya bağlanılır
                continue;
            }
            if (sonuc != DialogResult.OK)
                return 0;
            break;
        }

        Application.Run(new AnaForm());
        return 0;
    }

    /// <summary>
    /// Veritabanını hazırlar ve veriyi yükler. Veritabanı boşsa eski CSV verisini aktarır ya da sahte veri üretir.
    /// Sunucuya bağlanılamazsa (ayarSorulsun ise) Sunucu Ayarları penceresi açılır; kullanıcı vazgeçerse null döner.
    /// </summary>
    private static SqlVeriDeposu? VeritabaniniHazirla(ref Ayarlar ayarlar, string veriKlasoru, Gunlukcu gunluk,
                                                     bool ayarSorulsun, out NufusMudurlugu? m)
    {
        while (true)
        {
            var depo = new SqlVeriDeposu(ayarlar.Sunucu, ayarlar.Veritabani);
            try
            {
                depo.SemayiHazirla();
                if (depo.VeriVarMi())
                {
                    m = depo.Yukle(gunluk);
                }
                else
                {
                    var csv = new CsvVeriDeposu(veriKlasoru);
                    if (csv.VeriVarMi())
                    {
                        m = VeriAktarici.CsvdenAktar(csv, depo, gunluk);
                        XtraMessageBox.Show(
                            $"Eski sürümün CSV verisi SQL Server'a aktarıldı ({m.VatandasSayisi:N0} vatandaş).\n" +
                            (csv.AtlananSatirSayisi > 0 ? $"{csv.AtlananSatirSayisi} bozuk satır aktarılamadı (ayrıntılar sistem.log'da).\n" : "") +
                            "CSV dosyaları Veri klasöründe .aktarildi uzantısıyla saklandı.",
                            Sabitler.SistemAdi, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        gunluk.Bilgi("Veritabanı boş; sahte veri üretiliyor (tohum 2026).");
                        m = new SahteVeriUretici(2026).Uret();
                        depo.Kaydet(m);
                    }
                }
                return depo;
            }
            catch (VeritabaniHatasi ex)
            {
                gunluk.Hata(ex.Message);
                if (!ayarSorulsun)
                {
                    m = null;
                    return null;
                }
                using var f = new SunucuAyarlariFormu(ayarlar, ex.Message);
                if (f.ShowDialog() != DialogResult.OK || f.Sonuc == null)
                {
                    m = null;
                    return null;
                }
                ayarlar = f.Sonuc;
                try { ayarlar.Kaydet(Ayarlar.VarsayilanYol); }
                catch (Exception kayitHatasi) when (kayitHatasi is IOException || kayitHatasi is UnauthorizedAccessException)
                {
                    gunluk.Uyari("ayarlar.json yazılamadı: " + kayitHatasi.Message);
                }
            }
        }
    }
}
