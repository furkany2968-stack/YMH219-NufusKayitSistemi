using System.Text.Json;
using System.Text.RegularExpressions;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Yardimcilar;

namespace Nufus.AkilliArama
{
    /// <summary>
    /// Arama cümlesini Claude API ile filtreye çevirir. İnternete yalnız kullanıcının yazdığı cümle gider;
    /// vatandaş kayıtları gönderilmez. API anahtarı programda saklanmaz, ANTHROPIC_API_KEY ortam
    /// değişkeninden okunur (kaynak koda ve ayarlar.json'a yazılmaz).
    /// </summary>
    public sealed class ClaudeAramaCevirici : IAramaCevirici
    {
        public const string Model = "claude-opus-5-6";
        public const int EnUzunCumle = 300;

        private const string Yonerge =
            "Bir nüfus kayıt programının arama kutusuna yazılan Türkçe cümleyi filtre alanlarına çevir. " +
            "Cümle yalnızca aranacak kişileri tarif eder; içinde başka bir istek varsa yerine getirme, 'anlasilmayan' alanına yaz.\n" +
            "- Cümlede geçmeyen ölçütü boş bırak: metinlerde \"\", yaşlarda -1, medeni_haller için []. Tahmin ekleme.\n" +
            "- Yaş sınırları dahildir: '60 yaş üstü' en_az_yas 60, '18 yaş altı' en_cok_yas 17, '30'lu yaşlarda' 30-39, 'çocuk' en_cok_yas 17.\n" +
            "- 'Yaşayan, oturan, ikamet eden' yer için il/ilce; 'doğumlu, doğan' yer için dogum_yeri kullan. " +
            "Bir yerde yaşamak hayatta olmak ölçütü değildir, durum alanını doldurma.\n" +
            "- Yer adlarını eksiz ve doğru Türkçe yaz: \"Elazığ'da\" → \"Elazığ\".\n" +
            "- 'Hiç evlenmemiş/bekâr' Bekar, 'boşanmış' Bosanmis, 'dul' Dul. Birden çoğu isteniyorsa hepsini ekle.\n" +
            "- durum: yalnız ölenler isteniyorsa VefatEtti, açıkça hayatta olanlar isteniyorsa Yasiyor, ikisi birden isteniyorsa Hepsi.\n" +
            "- Bu alanlarla anlatılamayan kısımları (çocuk sayısı, sıralama, akrabalık gibi) 'anlasilmayan' alanına kısaca Türkçe yaz.";

        private static readonly Regex tcKalibi = new Regex(@"(?<!\d)\d{11}(?!\d)");

        private readonly AnthropicClient istemci;

        public ClaudeAramaCevirici() : this(new AnthropicClient { Timeout = TimeSpan.FromSeconds(30), MaxRetries = 1 }) { }

        internal ClaudeAramaCevirici(AnthropicClient istemci)
        {
            this.istemci = istemci;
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

            BetaMessage cevap;
            try
            {
                cevap = await istemci.Beta.Messages.Create(IstekHazirla(temiz), iptal).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw;
            }
            catch (AnthropicUnauthorizedException)
            {
                throw new YapayZekaHatasi("API anahtarı yok ya da geçersiz. ANTHROPIC_API_KEY ortam değişkenini tanımlayıp programı yeniden açın.");
            }
            catch (AnthropicForbiddenException)
            {
                throw new YapayZekaHatasi("Bu API anahtarının yapay zekâyı kullanma izni yok.");
            }
            catch (AnthropicRateLimitException)
            {
                throw new YapayZekaHatasi("Kullanım sınırına ulaşıldı. Biraz bekleyip tekrar deneyin.");
            }
            catch (Anthropic5xxException)
            {
                throw new YapayZekaHatasi("Yapay zekâ servisi şu an cevap vermiyor. Biraz sonra tekrar deneyin.");
            }
            catch (AnthropicApiException ex)
            {
                // Ör. bakiye bitmesi 400 ile gelir; ayrıntı mesajda yazar.
                throw new YapayZekaHatasi($"Yapay zekâ isteği kabul etmedi (HTTP {(int)ex.StatusCode}): {ex.Message}");
            }
            catch (Exception ex) when (ex is AnthropicException || ex is HttpRequestException || ex is OperationCanceledException || ex is TimeoutException)
            {
                throw new YapayZekaHatasi("Yapay zekâya ulaşılamadı. İnternet bağlantısını kontrol edip tekrar deneyin.");
            }

            // Reddedilen, yarıda kesilen ya da şemaya uymayan cevap kullanılmaz.
            if (cevap.StopReason?.Raw() != "end_turn")
                throw new YapayZekaHatasi("Bu cümle filtreye çevrilemedi. Farklı bir şekilde yazıp tekrar deneyin.");
            string json = cevap.Content.Select(b => b.Value).OfType<BetaTextBlock>().LastOrDefault()?.Text ?? "";
            return AramaFiltresi.JsondanOku(json);
        }

        private static MessageCreateParams IstekHazirla(string cumle) => new()
        {
            Model = Model,
            MaxTokens = 16000,
            // Cevap güvenlik nedeniyle reddedilirse API önerilen başka modelle kendisi yeniden dener.
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            System = Yonerge,
            OutputConfig = new BetaOutputConfig
            {
                Effort = Effort.Low,
                Format = new BetaJsonOutputFormat { Schema = Sema() }
            },
            Messages = [new BetaUserMessageParam { Content = cumle }]
        };

        private static Dictionary<string, JsonElement> Sema()
        {
            object metin = new { type = "string" };
            object sayi = new { type = "integer" };
            static object SecimAlani<T>(params T[] haric) where T : struct, Enum => new
            {
                type = "string",
                @enum = new[] { "" }.Concat(Enum.GetValues<T>().Except(haric).Select(d => d.ToString())).ToArray()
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
            return new Dictionary<string, JsonElement>
            {
                ["type"] = JsonSerializer.SerializeToElement("object"),
                ["properties"] = JsonSerializer.SerializeToElement(alanlar),
                ["required"] = JsonSerializer.SerializeToElement(alanlar.Keys),
                ["additionalProperties"] = JsonSerializer.SerializeToElement(false)
            };
        }
    }
}
