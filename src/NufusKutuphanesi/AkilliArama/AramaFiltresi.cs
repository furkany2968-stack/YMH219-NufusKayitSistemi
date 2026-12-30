using System.Text.Json;
using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Yardimcilar;

namespace Nufus.AkilliArama
{
    /// <summary>Aramada yaşayan/vefat etmiş ayrımı. Belirtilmedi: listedeki "Vefat edenleri göster" ayarı geçerlidir.</summary>
    public enum DurumSecimi { Belirtilmedi, Yasiyor, VefatEtti, Hepsi }

    /// <summary>
    /// Arama cümlesinden çıkarılan ölçütler. Yapay zekâ yalnızca bu alanları doldurur;
    /// kayıtlara bakan ve eleyen kod burasıdır. Boş (null) ölçüt "fark etmez" demektir.
    /// </summary>
    public sealed class AramaFiltresi
    {
        public const int EnBuyukYas = 150;

        /// <summary>Yapay zekânın "bu seçim cümlede geçmiyor" cevabı.</summary>
        public const string SecimYok = "yok";

        public string? Ad { get; init; }
        public string? Soyad { get; init; }
        public Cinsiyet? Cinsiyet { get; init; }
        public IReadOnlyList<MedeniHal> MedeniHaller { get; init; } = Array.Empty<MedeniHal>();
        public int? EnAzYas { get; init; }
        public int? EnCokYas { get; init; }
        public string? Il { get; init; }
        public string? Ilce { get; init; }
        public string? DogumYeri { get; init; }
        public string? Meslek { get; init; }
        public KanGrubu? KanGrubu { get; init; }
        public DurumSecimi Durum { get; init; }

        /// <summary>Cümlenin filtreye çevrilemeyen kısmı; kullanıcıya gösterilir.</summary>
        public string? Anlasilmayan { get; init; }

        public bool BosMu =>
            Ad == null && Soyad == null && Cinsiyet == null && MedeniHaller.Count == 0 && EnAzYas == null && EnCokYas == null
            && Il == null && Ilce == null && DogumYeri == null && Meslek == null && KanGrubu == null
            && Durum == DurumSecimi.Belirtilmedi;

        public bool Uyuyor(Vatandas v, bool vefatlarGosterilsin)
        {
            bool durumUygun = Durum switch
            {
                DurumSecimi.Yasiyor => v.YasiyorMu,
                DurumSecimi.VefatEtti => !v.YasiyorMu,
                DurumSecimi.Hepsi => true,
                _ => vefatlarGosterilsin || v.YasiyorMu
            };
            if (!durumUygun) return false;
            if (Ad != null && !MetinYardimcisi.Iceriyor(v.Ad, Ad)) return false;
            if (Soyad != null && !MetinYardimcisi.Iceriyor(v.Soyad, Soyad)) return false;
            if (Cinsiyet != null && v.Cinsiyet != Cinsiyet) return false;
            if (MedeniHaller.Count > 0 && !MedeniHaller.Contains(v.MedeniHal)) return false;
            if (EnAzYas != null && v.YasHesapla() < EnAzYas) return false;
            if (EnCokYas != null && v.YasHesapla() > EnCokYas) return false;
            if (Il != null && !Ayni(v.Adres.Il, Il)) return false;
            if (Ilce != null && !Ayni(v.Adres.Ilce, Ilce)) return false;
            if (DogumYeri != null && !MetinYardimcisi.Iceriyor(v.DogumYeri, DogumYeri)) return false;
            if (Meslek != null && !MetinYardimcisi.Iceriyor(v.Meslek, Meslek)) return false;
            if (KanGrubu != null && v.KanGrubu != KanGrubu) return false;
            return true;
        }

        /// <summary>Uygulanan ölçütler, ekranda göstermek için: "İl: Elazığ, Yaş: 60 ve üzeri".</summary>
        public string Ozet()
        {
            var p = new List<string>();
            if (Ad != null) p.Add($"Ad: {Ad}");
            if (Soyad != null) p.Add($"Soyad: {Soyad}");
            if (Cinsiyet != null) p.Add($"Cinsiyet: {EnumMetinleri.Metin(Cinsiyet.Value)}");
            if (MedeniHaller.Count > 0) p.Add("Medeni hal: " + string.Join(" veya ", MedeniHaller.Select(EnumMetinleri.Metin)));
            if (EnAzYas != null && EnCokYas != null)
                p.Add(EnAzYas == EnCokYas ? $"Yaş: {EnAzYas}" : $"Yaş: {EnAzYas}–{EnCokYas}");
            else if (EnAzYas != null) p.Add($"Yaş: {EnAzYas} ve üzeri");
            else if (EnCokYas != null) p.Add($"Yaş: {EnCokYas} ve altı");
            if (Il != null) p.Add($"İl: {Il}");
            if (Ilce != null) p.Add($"İlçe: {Ilce}");
            if (DogumYeri != null) p.Add($"Doğum yeri: {DogumYeri}");
            if (Meslek != null) p.Add($"Meslek: {Meslek}");
            if (KanGrubu != null) p.Add($"Kan grubu: {EnumMetinleri.Metin(KanGrubu.Value)}");
            if (Durum == DurumSecimi.Yasiyor) p.Add("Yaşayanlar");
            if (Durum == DurumSecimi.VefatEtti) p.Add("Vefat edenler");
            if (Durum == DurumSecimi.Hepsi) p.Add("Yaşayan ve vefat eden");
            return string.Join(", ", p);
        }

        /// <summary>
        /// Yapay zekânın JSON cevabını okur. Cevaba güvenilmez: tanınmayan değer ya da saçma yaş aralığı
        /// sessizce yok sayılmaz, hata verilir (yoksa kullanıcı yanlış listeyi doğru sanırdı).
        /// Boş metin, "yok" ve -1 "ölçüt yok" anlamındadır.
        /// </summary>
        public static AramaFiltresi JsondanOku(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement k = belge.RootElement;
                int? enAz = Yas(k, "en_az_yas");
                int? enCok = Yas(k, "en_cok_yas");
                if (enAz > enCok)
                    throw new YapayZekaHatasi("Cümledeki yaş aralığı anlaşılamadı. Yaşı daha açık yazıp tekrar deneyin.");
                return new AramaFiltresi
                {
                    Ad = Metin(k, "ad"),
                    Soyad = Metin(k, "soyad"),
                    Cinsiyet = Secim<Cinsiyet>(k, "cinsiyet"),
                    MedeniHaller = k.GetProperty("medeni_haller").EnumerateArray()
                                    .Select(e => EnumOku<MedeniHal>(e.GetString())).Distinct().ToList(),
                    EnAzYas = enAz,
                    EnCokYas = enCok,
                    Il = Metin(k, "il"),
                    Ilce = Metin(k, "ilce"),
                    DogumYeri = Metin(k, "dogum_yeri"),
                    Meslek = Metin(k, "meslek"),
                    KanGrubu = Secim<KanGrubu>(k, "kan_grubu"),
                    Durum = Secim<DurumSecimi>(k, "durum") ?? DurumSecimi.Belirtilmedi,
                    Anlasilmayan = Metin(k, "anlasilmayan")
                };
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException || ex is FormatException)
            {
                throw new YapayZekaHatasi("Yapay zekânın cevabı okunamadı. Tekrar deneyin.");
            }
        }

        private static bool Ayni(string x, string y) =>
            string.Equals(MetinYardimcisi.BuyukHarf(x), MetinYardimcisi.BuyukHarf(y), StringComparison.Ordinal);

        private static string? Metin(JsonElement k, string alan)
        {
            string temiz = MetinYardimcisi.BoslukDuzelt(k.GetProperty(alan).GetString());
            return temiz.Length == 0 ? null : temiz;
        }

        private static int? Yas(JsonElement k, string alan)
        {
            int yas = k.GetProperty(alan).GetInt32();
            if (yas == -1) return null;
            if (yas < 0 || yas > EnBuyukYas)
                throw new YapayZekaHatasi("Cümledeki yaş anlaşılamadı. Yaşı daha açık yazıp tekrar deneyin.");
            return yas;
        }

        private static T? Secim<T>(JsonElement k, string alan) where T : struct, Enum
        {
            string? deger = Metin(k, alan);
            return deger == null || deger == SecimYok ? null : EnumOku<T>(deger);
        }

        private static T EnumOku<T>(string? deger) where T : struct, Enum
        {
            // Enum.TryParse "7" gibi sayıları da kabul eder; yalnız tanımlı adlar geçerli sayılır.
            if (deger != null && Enum.GetNames<T>().Contains(deger)) return Enum.Parse<T>(deger);
            throw new FormatException($"Tanınmayan değer: '{deger}'.");
        }
    }
}
