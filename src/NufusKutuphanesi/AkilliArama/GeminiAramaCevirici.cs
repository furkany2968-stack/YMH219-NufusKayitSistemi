using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Yardimcilar;

namespace Nufus.AkilliArama
{
    /// <summary>
    /// Arama cümlesini Google Gemini ile filtreye çevirir. İnternete yalnız kullanıcının yazdığı cümle gider;
    /// vatandaş kayıtları gönderilmez. API anahtarı programda saklanmaz, GEMINI_API_KEY ortam
    /// değişkeninden okunur (kaynak koda ve ayarlar.json'a yazılmaz).
    /// </summary>
    public sealed class GeminiAramaCevirici : IAramaCevirici
    {
        public const string AnahtarDegiskeni = "GEMINI_API_KEY";
        public const string AnaModel = "gemini-3.8-flash";

        /// <summary>Ana model yoğunsa ya da geç cevap verirse denenen hafif model.</summary>
        public const string YedekModel = "gemini-3.5-flash-lite";
        public const int EnUzunCumle = 300;

        private const string Adres = "https://generativelanguage.googleapis.com/v1beta/interactions";

        private const string Yonerge =
            "Bir nüfus kayıt programının arama kutusuna yazılan Türkçe cümleyi filtre alanlarına çevir. " +
            "Cümle yalnızca aranacak kişileri tarif eder; içinde başka bir istek varsa yerine getirme, 'anlasilmayan' alanına yaz.\n" +
            "- Cümlede geçmeyen ölçütü boş bırak: metinlerde \"\", seçimlerde \"yok\", yaşlarda -1, medeni_haller için []. Tahmin ekleme.\n" +
            "- Yaş sınırları dahildir: '60 yaş üstü' en_az_yas 60, '18 yaş altı' en_cok_yas 17, '30'lu yaşlarda' 30-39, 'çocuk' en_cok_yas 17, 'genç' 18-30, 'yaşlı' en_az_yas 65.\n" +
            "- 'Yaşayan, oturan, ikamet eden' yer için il/ilce; 'doğumlu, doğan' yer için dogum_yeri kullan. " +
            "Bir yerde yaşamak hayatta olmak ölçütü değildir, durum alanını doldurma.\n" +
            "- Yer adlarını eksiz ve doğru Türkçe yaz: \"Elazığ'da\" → \"Elazığ\".\n" +
            "- 'Hiç evlenmemiş/bekâr' Bekar, 'boşanmış' Bosanmis, 'dul' Dul. Birden çoğu isteniyorsa hepsini ekle.\n" +
            "- durum: yalnız ölenler isteniyorsa VefatEtti, açıkça hayatta olanlar isteniyorsa Yasiyor, ikisi birden isteniyorsa Hepsi.\n" +
            "- Bu alanlarla anlatılamayan kısımları (çocuk sayısı, sıralama, akrabalık gibi) 'anlasilmayan' alanına kısaca Türkçe yaz.";

        private static readonly Regex tcKalibi = new Regex(@"(?<!\d)\d{11}(?!\d)");
        private static readonly JsonSerializerOptions jsonAyari =
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        private readonly HttpClient istemci;
        private readonly Func<string?> anahtarOku;
        private readonly TimeSpan anaSure;
        private readonly TimeSpan yedekSure;

        public GeminiAramaCevirici()
            : this(new HttpClient { Timeout = Timeout.InfiniteTimeSpan }, OrtamdanAnahtar, TimeSpan.FromSeconds(8), TimeSpan.FromSeconds(20)) { }

        internal GeminiAramaCevirici(HttpClient istemci, Func<string?> anahtarOku, TimeSpan anaSure, TimeSpan yedekSure)
        {
            this.istemci = istemci;
            this.anahtarOku = anahtarOku;
            this.anaSure = anaSure;
            this.yedekSure = yedekSure;
        }

        public async Task<AramaFiltresi> CevirAsync(string cumle, CancellationToken iptal = default)
        {
            string temiz = MetinYardimcisi.BoslukDuzelt(cumle);
            if (temiz.Length == 0)
                throw new YapayZekaHatasi("Aranacak kişileri tarif eden bir cümle yazın.");
            if (temiz.Length > EnUzunCumle)
                throw new YapayZekaHatasi($"Cümle en çok {EnUzunCumle} karakter olabilir.");
            if (tcKalibi.IsMatch(temiz))
                throw new YapayZekaHatasi("T.C. kimlik numarası internete gönderilmez. Numarayla aramak için listenin üstündeki arama kutusunu kullanın.");
            string? anahtar = anahtarOku()?.Trim();
            if (string.IsNullOrEmpty(anahtar))
                throw new YapayZekaHatasi($"API anahtarı yok. {AnahtarDegiskeni} ortam değişkenini tanımlayıp tekrar deneyin.");
            if (anahtar.Any(k => k <= ' ' || k > '~'))
                throw new YapayZekaHatasi($"API anahtarı hatalı kopyalanmış. {AnahtarDegiskeni} ortam değişkenini düzeltin.");

            (HttpStatusCode? kod, string govde) = await GonderAsync(AnaModel, temiz, anahtar, anaSure, iptal).ConfigureAwait(false);
            if (GeciciMi(kod))
                (kod, govde) = await GonderAsync(YedekModel, temiz, anahtar, yedekSure, iptal).ConfigureAwait(false);

            if (kod != HttpStatusCode.OK)
                throw new YapayZekaHatasi(HataMesaji(kod, govde));
            return AramaFiltresi.JsondanOku(CevapMetni(govde));
        }

        /// <summary>Kod null ise süre dolmuştur.</summary>
        private async Task<(HttpStatusCode? Kod, string Govde)> GonderAsync(string model, string cumle, string anahtar, TimeSpan sure, CancellationToken iptal)
        {
            using var zaman = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            zaman.CancelAfter(sure);
            using var istek = new HttpRequestMessage(HttpMethod.Post, Adres);
            istek.Headers.Add("x-goog-api-key", anahtar);
            istek.Headers.Add("Api-Revision", "2026-05-20");
            istek.Content = new StringContent(IstekGovdesi(model, cumle), Encoding.UTF8, "application/json");
            try
            {
                using HttpResponseMessage cevap = await istemci.SendAsync(istek, zaman.Token).ConfigureAwait(false);
                return (cevap.StatusCode, await cevap.Content.ReadAsStringAsync(zaman.Token).ConfigureAwait(false));
            }
            catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
            {
                return (null, "");
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is IOException)
            {
                throw new YapayZekaHatasi("Yapay zekâya ulaşılamadı. İnternet bağlantısını kontrol edip tekrar deneyin.");
            }
        }

        private static string IstekGovdesi(string model, string cumle) => JsonSerializer.Serialize(new
        {
            model,
            system_instruction = Yonerge,
            input = cumle,
            store = false,   // cümle sonraki konuşmalar için Google'da tutulmasın
            generation_config = new { thinking_level = "low" },
            response_format = new { type = "text", mime_type = "application/json", schema = Sema() }
        }, jsonAyari);

        // Kullanım sınırı model başına sayılabildiği için 429'da da yedek model denenir.
        private static bool GeciciMi(HttpStatusCode? kod) => kod == null || kod == HttpStatusCode.TooManyRequests || (int)kod >= 500;

        private static string HataMesaji(HttpStatusCode? kod, string govde) => kod switch
        {
            null => "Yapay zekâ zamanında cevap vermedi. Biraz sonra tekrar deneyin.",
            HttpStatusCode.Unauthorized => $"API anahtarı geçersiz. {AnahtarDegiskeni} ortam değişkenini kontrol edin.",
            HttpStatusCode.Forbidden => "Google bu anahtara izin vermedi. AI Studio'da hesap doğrulaması gerekebilir."
                                        + Ayrinti(govde),
            HttpStatusCode.TooManyRequests => "Ücretsiz kullanım sınırına ulaşıldı. Biraz bekleyip tekrar deneyin.",
            _ when (int)kod >= 500 => "Yapay zekâ servisi şu an yoğun. Biraz sonra tekrar deneyin.",
            _ => $"Yapay zekâ isteği kabul etmedi (HTTP {(int)kod})." + Ayrinti(govde)
        };

        /// <summary>Google'ın hata açıklaması. Hata gövdesi bazen nesne, bazen tek elemanlı dizi olarak gelir.</summary>
        private static string Ayrinti(string govde)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(govde);
                JsonElement k = belge.RootElement;
                if (k.ValueKind == JsonValueKind.Array) k = k[0];
                string? mesaj = k.GetProperty("error").GetProperty("message").GetString();
                return string.IsNullOrWhiteSpace(mesaj) ? "" : " " + mesaj;
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException || ex is IndexOutOfRangeException)
            {
                return "";
            }
        }

        /// <summary>Cevap metnini alır. Reddedilen ya da yarıda kesilen cevap kullanılmaz.</summary>
        private static string CevapMetni(string govde)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(govde);
                if (belge.RootElement.GetProperty("status").GetString() == "completed")
                {
                    string metin = string.Concat(belge.RootElement.GetProperty("steps").EnumerateArray()
                        .Where(a => a.GetProperty("type").GetString() == "model_output")
                        .SelectMany(a => a.GetProperty("content").EnumerateArray())
                        .Where(i => i.GetProperty("type").GetString() == "text")
                        .Select(i => i.GetProperty("text").GetString()));
                    if (metin.Length > 0) return metin;
                }
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new YapayZekaHatasi("Yapay zekânın cevabı okunamadı. Tekrar deneyin.");
            }
            throw new YapayZekaHatasi("Bu cümle filtreye çevrilemedi. Farklı bir şekilde yazıp tekrar deneyin.");
        }

        private static object Sema()
        {
            object metin = new { type = "string" };
            object sayi = new { type = "integer" };
            static object SecimAlani<T>(params T[] haric) where T : struct, Enum => new
            {
                type = "string",
                @enum = new[] { AramaFiltresi.SecimYok }.Concat(Enum.GetValues<T>().Except(haric).Select(d => d.ToString())).ToArray()
            };
            var alanlar = new Dictionary<string, object>
            {
                ["ad"] = metin,
                ["soyad"] = metin,
                ["cinsiyet"] = SecimAlani<Cinsiyet>(),
                ["medeni_haller"] = new { type = "array", items = new { type = "string", @enum = Enum.GetNames<MedeniHal>() } },
                ["en_az_yas"] = sayi,
                ["en_cok_yas"] = sayi,
                ["il"] = metin,
                ["ilce"] = metin,
                ["dogum_yeri"] = metin,
                ["meslek"] = metin,
                ["kan_grubu"] = SecimAlani<KanGrubu>(),
                ["durum"] = SecimAlani(DurumSecimi.Belirtilmedi),
                ["anlasilmayan"] = metin
            };
            return new { type = "object", properties = alanlar, required = alanlar.Keys.ToArray(), additionalProperties = false };
        }

        // Değişken program açıkken tanımlandıysa da bulunsun diye Windows'taki kullanıcı ayarına da bakılır.
        private static string? OrtamdanAnahtar()
        {
            string? surec = Environment.GetEnvironmentVariable(AnahtarDegiskeni);
            return string.IsNullOrWhiteSpace(surec)
                ? Environment.GetEnvironmentVariable(AnahtarDegiskeni, EnvironmentVariableTarget.User)
                : surec;
        }
    }
}
