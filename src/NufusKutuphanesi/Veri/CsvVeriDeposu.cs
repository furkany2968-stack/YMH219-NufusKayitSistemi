using System.Globalization;
using System.Text;
using Nufus.Gunluk;
using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Yardimcilar;
using IslemKaydi = Nufus.Islemler.Kayit;

namespace Nufus.Veri
{
    /// <summary>
    /// Hafta 11: verileri ';' ayraçlı CSV dosyalarında saklar (StreamWriter / StreamReader).
    /// Hafta 8: satırlar Split ile ayrılır, Join ile birleştirilir.
    /// Güvenli yazma: önce .tmp dosyasına yazılır, bitince asıl dosyanın yerine taşınır;
    /// yazma yarıda kalırsa eski dosya bozulmaz.
    /// Okumada bozuk bir satır programı çökertmez: atlanır ve günlüğe uyarı yazılır.
    /// </summary>
    public class CsvVeriDeposu : IVeriDeposu
    {
        public const string VatandasDosyasi = "vatandaslar.csv";
        public const string PersonelDosyasi = "personel.csv";
        public const string IslemDosyasi = "islemler.csv";

        private const char Ayrac = ';';
        private const string TarihBicimi = "yyyy-MM-dd";
        private const string ZamanBicimi = "yyyy-MM-dd HH:mm:ss";
        private static readonly CultureInfo Degismez = CultureInfo.InvariantCulture;

        private static readonly string[] vatandasBasliklari =
        {
            "Tc", "Ad", "Soyad", "Cinsiyet", "DogumTarihi", "DogumYeri", "AnneTc", "BabaTc", "EsTc",
            "MedeniHal", "KanGrubu", "Meslek", "KizlikSoyadi", "Il", "Ilce", "Mahalle", "AdresDetay",
            "OlumTarihi", "Telefon", "Eposta"
        };
        private static readonly string[] personelBasliklari = { "KullaniciAdi", "Ad", "Soyad", "Yetki", "SifreOzeti" };
        private static readonly string[] islemBasliklari = { "Tarih", "Tur", "Tc", "Aciklama", "Personel" };

        public CsvVeriDeposu(string klasor)
        {
            Klasor = klasor;
        }

        public string Klasor { get; }

        /// <summary>Son Yukle çağrısında bozuk olduğu için atlanan satır sayısı.</summary>
        public int AtlananSatirSayisi { get; private set; }

        public bool VeriVarMi() => File.Exists(Path.Combine(Klasor, VatandasDosyasi));

        // =================== KAYDET ===================

        public void Kaydet(NufusMudurlugu m) => Yaz(m, sifreOzetiyle: true);

        private void Yaz(NufusMudurlugu m, bool sifreOzetiyle)
        {
            if (!Directory.Exists(Klasor))
                Directory.CreateDirectory(Klasor);

            var personelSatirlari = new List<string[]>();
            foreach (Personel p in m.Personeller)
            {
                string[] alanlar = { p.KullaniciAdi, p.Ad, p.Soyad, p.Yetki.ToString(), p.SifreOzeti };
                personelSatirlari.Add(sifreOzetiyle ? alanlar : alanlar[..^1]);   // son alan: SifreOzeti
            }

            var vatandasSatirlari = new List<string[]>();
            foreach (Vatandas v in m.Vatandaslar)
                vatandasSatirlari.Add(KayitDonusturucu.VatandasAlanlari(v));

            var islemSatirlari = new List<string[]>();
            foreach (IslemKaydi k in m.IslemKayitlari)
                islemSatirlari.Add(new[] { k.Tarih.ToString(ZamanBicimi, Degismez), k.Tur.ToString(), k.Tc, k.Aciklama, k.Personel });

            GuvenliYaz(PersonelDosyasi, sifreOzetiyle ? personelBasliklari : personelBasliklari[..^1], personelSatirlari);
            GuvenliYaz(VatandasDosyasi, vatandasBasliklari, vatandasSatirlari);
            GuvenliYaz(IslemDosyasi, islemBasliklari, islemSatirlari);
        }

        /// <summary>
        /// Kullanıcının dışarı alacağı kopya: Kaydet ile aynı, ancak personel dosyasında şifre özeti sütunu yoktur.
        /// </summary>
        public void DisaAktar(NufusMudurlugu m) => Yaz(m, sifreOzetiyle: false);

        private void GuvenliYaz(string dosyaAdi, string[] basliklar, List<string[]> satirlar)
        {
            string hedef = Path.Combine(Klasor, dosyaAdi);
            string gecici = hedef + ".tmp";

            using (StreamWriter yazici = new StreamWriter(gecici, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine(string.Join(Ayrac, basliklar));
                foreach (string[] alanlar in satirlar)
                {
                    for (int i = 0; i < alanlar.Length; i++)
                        alanlar[i] = MetinYardimcisi.CsvTemizle(alanlar[i]);
                    yazici.WriteLine(string.Join(Ayrac, alanlar));
                }
            }
            File.Move(gecici, hedef, true);   // true = varsa üzerine yaz
        }

        // =================== YÜKLE ===================

        public NufusMudurlugu Yukle(Gunlukcu? gunluk = null)
        {
            var m = new NufusMudurlugu();
            AtlananSatirSayisi = 0;

            SatirlariOku(PersonelDosyasi, personelBasliklari.Length, gunluk, alanlar =>
                m.PersonelEkle(new Personel(alanlar[0], alanlar[1], alanlar[2], KayitDonusturucu.EnumAl<Yetki>(alanlar[3]), alanlar[4])));

            SatirlariOku(VatandasDosyasi, vatandasBasliklari.Length, gunluk, alanlar =>
                m.VatandasEkle(KayitDonusturucu.VatandasOlustur(alanlar)));

            SatirlariOku(IslemDosyasi, islemBasliklari.Length, gunluk, alanlar =>
                m.YuklenenKaydiEkle(new IslemKaydi(
                    DateTime.ParseExact(alanlar[0], ZamanBicimi, Degismez),
                    KayitDonusturucu.EnumAl<IslemTuru>(alanlar[1]), alanlar[2], alanlar[3], alanlar[4])));

            gunluk?.Bilgi($"Veriler yüklendi: {m.VatandasSayisi} vatandaş, {m.Personeller.Count} personel, {m.IslemKayitlari.Count} işlem kaydı.");
            return m;
        }

        /// <summary>
        /// Dosyayı satır satır okur; her geçerli satır için islem metodunu çağırır (Action temsilcisi).
        /// Bozuk satırlar atlanıp günlüğe yazılır.
        /// </summary>
        private void SatirlariOku(string dosyaAdi, int alanSayisi, Gunlukcu? gunluk, Action<string[]> islem)
        {
            string yol = Path.Combine(Klasor, dosyaAdi);
            if (!File.Exists(yol))
                return;

            int atlanan = 0;
            using (StreamReader okuyucu = new StreamReader(yol, Encoding.UTF8))
            {
                string? satir;
                int satirNo = 0;
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    satirNo++;
                    if (satirNo == 1 || string.IsNullOrWhiteSpace(satir))
                        continue;   // başlık satırı veya boş satır

                    try
                    {
                        string[] alanlar = satir.Split(Ayrac);
                        if (alanlar.Length != alanSayisi)
                            throw new GecersizVeriHatasi($"{alanSayisi} alan bekleniyordu, {alanlar.Length} alan bulundu.");
                        for (int i = 0; i < alanlar.Length; i++)
                            alanlar[i] = alanlar[i].Trim();
                        islem(alanlar);
                    }
                    catch (Exception ex) when (ex is NufusHatasi || ex is FormatException)
                    {
                        atlanan++;
                        gunluk?.Uyari($"{dosyaAdi} {satirNo}. satır atlandı: {ex.Message}");
                    }
                }
            }

            if (atlanan > 0)
            {
                // Bir sonraki kayıt bu satırları dosyadan siler; önce orijinal dosyanın yedeği alınır.
                File.Copy(yol, yol + ".bak", true);
                AtlananSatirSayisi += atlanan;
                gunluk?.Uyari($"{dosyaAdi}: {atlanan} bozuk satır atlandı; orijinal dosya {dosyaAdi}.bak olarak yedeklendi.");
            }
        }
    }
}
