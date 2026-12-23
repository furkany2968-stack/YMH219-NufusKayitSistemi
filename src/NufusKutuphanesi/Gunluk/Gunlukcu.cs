using System.Diagnostics;
using System.Text;

namespace Nufus.Gunluk
{
    /// <summary>
    /// Hafta 11: StreamWriter ile dosyaya ekleme, StreamReader ile satır satır okuma, Path ve Directory kullanımı.
    /// Hafta 11: önişlemci. HATA_AYIKLAMA sembolü (Debug derlemesinde tanımlı) varsa her satır
    /// Visual Studio'nun Çıktı penceresine de yazılır; Release derlemesinde bu satırlar hiç derlenmez.
    /// </summary>
    public class Gunlukcu
    {
        public const string DosyaAdi = "sistem.log";
        private static readonly object kilit = new object();

        public Gunlukcu(string klasor)
        {
            Klasor = klasor;
            Dosya = Path.Combine(klasor, DosyaAdi);
        }

        public string Klasor { get; }
        public string Dosya { get; }

        public void Bilgi(string mesaj) => Yaz(new Kayit(DateTime.Now, "BILGI", mesaj));
        public void Uyari(string mesaj) => Yaz(new Kayit(DateTime.Now, "UYARI", mesaj));
        public void Hata(string mesaj) => Yaz(new Kayit(DateTime.Now, "HATA", mesaj));

        public void Yaz(Kayit kayit)
        {
#if HATA_AYIKLAMA
            Debug.WriteLine($"[DEBUG] {kayit.SatirOlustur()}");
#endif
            lock (kilit)
            {
                try
                {
                    if (!Directory.Exists(Klasor))
                        Directory.CreateDirectory(Klasor);

                    // true = dosyanın sonuna ekle (append)
                    using (StreamWriter yazici = new StreamWriter(Dosya, true, Encoding.UTF8))
                    {
                        yazici.WriteLine(kayit.SatirOlustur());
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Günlüğe yazılamaması (dosya kilitli, salt okunur) programı durdurmamalı.
                    Debug.WriteLine($"Günlüğe yazılamadı: {ex.Message}");
                }
            }
        }

        public List<Kayit> Oku()
        {
            var liste = new List<Kayit>();
            if (!File.Exists(Dosya))
                return liste;

            lock (kilit)
            {
                using (StreamReader okuyucu = new StreamReader(Dosya, Encoding.UTF8))
                {
                    string? satir;
                    while ((satir = okuyucu.ReadLine()) != null)
                    {
                        if (Kayit.TryAyristir(satir, out Kayit? k))
                            liste.Add(k!);
                    }
                }
            }
            return liste;
        }
    }
}
