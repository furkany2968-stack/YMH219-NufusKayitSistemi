using Nufus.Gunluk;
using Nufus.Hatalar;
using Nufus.Modeller;
using IslemKaydi = Nufus.Islemler.Kayit;

namespace Nufus.Veri
{
    /// <summary>
    /// Eski sürümün CSV dosyalarındaki veriyi SQL Server'a taşır.
    /// Veritabanındaki ilişkiler (foreign key) gerçek olduğu için önce veri temizlenir:
    /// var olmayan kişiyi gösteren anne/baba/eş bağlantısı boşaltılır, var olmayan personelin işlem kaydı atlanır.
    /// Başarılı aktarımdan sonra CSV dosyaları ".aktarildi" uzantısıyla yeniden adlandırılır (bir daha aktarılmasın).
    /// </summary>
    public static class VeriAktarici
    {
        public const string AktarildiUzantisi = ".aktarildi";

        /// <summary>CSV verisini SQL'e yazar ve kaydedilen müdürlüğü döndürür (uygulama bu nesneyle devam eder).</summary>
        public static NufusMudurlugu CsvdenAktar(CsvVeriDeposu csv, SqlVeriDeposu sql, Gunlukcu? gunluk = null)
        {
            NufusMudurlugu eski = csv.Yukle(gunluk);
            // Dışa aktarılan kopyada şifre yoktur: aktarılsaydı kimse giriş yapamazdı.
            if (eski.Personeller.Count == 0)
                throw new VeritabaniHatasi(
                    $"'{csv.Klasor}' klasöründeki CSV dosyalarında giriş yapabilecek personel yok; veri aktarılmadı. " +
                    "Dışa aktarılan CSV dosyaları şifre içermediği için geri yüklenemez. Bu dosyaları klasörden kaldırıp yeniden deneyin.");
            var yeni = new NufusMudurlugu();

            foreach (Personel p in eski.Personeller)
                yeni.PersonelEkle(p);

            foreach (Vatandas v in eski.Vatandaslar)
            {
                if (v.AnneTc != null && eski.Bul(v.AnneTc) == null)
                {
                    gunluk?.Uyari($"Aktarım: {v.TamAd()} ({v.Tc}) için kayıtlı anne {v.AnneTc} bulunamadı; bağlantı boşaltıldı.");
                    v.AnneTc = null;
                }
                if (v.BabaTc != null && eski.Bul(v.BabaTc) == null)
                {
                    gunluk?.Uyari($"Aktarım: {v.TamAd()} ({v.Tc}) için kayıtlı baba {v.BabaTc} bulunamadı; bağlantı boşaltıldı.");
                    v.BabaTc = null;
                }
                if (v.EsTc != null && eski.Bul(v.EsTc) == null)
                {
                    gunluk?.Uyari($"Aktarım: {v.TamAd()} ({v.Tc}) için kayıtlı eş {v.EsTc} bulunamadı; bağlantı boşaltıldı.");
                    v.EsTc = null;
                }
                yeni.VatandasEkle(v);
            }

            var personeller = new HashSet<string>(eski.Personeller.Select(p => p.KullaniciAdi));
            foreach (IslemKaydi k in eski.IslemKayitlari)
            {
                if (!personeller.Contains(k.Personel))
                {
                    gunluk?.Uyari($"Aktarım: '{k.Personel}' personeli bulunamadığı için {k.Tarih:dd.MM.yyyy HH:mm} tarihli işlem kaydı atlandı.");
                    continue;
                }
                yeni.YuklenenKaydiEkle(k);
            }

            sql.Kaydet(yeni);

            foreach (string ad in new[] { CsvVeriDeposu.VatandasDosyasi, CsvVeriDeposu.PersonelDosyasi, CsvVeriDeposu.IslemDosyasi })
            {
                string yol = Path.Combine(csv.Klasor, ad);
                if (File.Exists(yol))
                    File.Move(yol, yol + AktarildiUzantisi, true);
            }
            gunluk?.Bilgi($"CSV verisi SQL Server'a aktarıldı: {yeni.VatandasSayisi} vatandaş, {yeni.Personeller.Count} personel, " +
                          $"{yeni.IslemKayitlari.Count} işlem kaydı. CSV dosyaları '{AktarildiUzantisi}' uzantısıyla saklandı.");
            return yeni;
        }
    }
}
