using System.Net;
using System.Text;
using System.Text.Json;
using Nufus.AkilliArama;
using Nufus.Hatalar;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class AkilliAramaTestleri
{
    private static string Json(string cinsiyet = "yok", string[]? medeni = null, int enAz = -1, int enCok = -1,
        string il = "", string kan = "yok", string durum = "yok", string anlasilmayan = "") => JsonSerializer.Serialize(new
    {
        ad = "", soyad = "", cinsiyet, medeni_haller = medeni ?? [], en_az_yas = enAz, en_cok_yas = enCok, il, ilce = "",
        dogum_yeri = "", meslek = "", kan_grubu = kan, durum, anlasilmayan
    });

    private static Vatandas Kisi(int yas, Cinsiyet c = Cinsiyet.Kadin) =>
        Ornek.Vatandas(cinsiyet: c, dogum: DateTime.Today.AddYears(-yas));

    // ---------- Filtre ----------

    [Fact]
    public void Filtre_OrnekCumle_YalnizUyanKisiyiBulur()
    {
        var f = AramaFiltresi.JsondanOku(Json("Kadin", ["Evli"], enAz: 60, il: "elazığ"));
        Vatandas uyan = Kisi(60); uyan.MedeniHal = MedeniHal.Evli;
        Vatandas genc = Kisi(59); genc.MedeniHal = MedeniHal.Evli;
        Vatandas bekar = Kisi(70);
        Vatandas erkek = Kisi(70, Cinsiyet.Erkek); erkek.MedeniHal = MedeniHal.Evli;
        Vatandas baskaIl = Ornek.Vatandas(dogum: DateTime.Today.AddYears(-70), adres: new Adres("Malatya", "Merkez", "A", "B"));
        baskaIl.MedeniHal = MedeniHal.Evli;

        Assert.Equal([uyan], new[] { uyan, genc, bekar, erkek, baskaIl }.Where(v => f.Uyuyor(v, false)));
        Assert.Equal("Cinsiyet: Kadın, Medeni hal: Evli, Yaş: 60 ve üzeri, İl: elazığ", f.Ozet());
    }

    [Fact]
    public void Filtre_TurkceBuyukKucukHarf_IlleriAyirtEtmez()
    {
        Vatandas v = Ornek.Vatandas(adres: new Adres("İstanbul", "Şişli", "A", "B"));
        Assert.True(AramaFiltresi.JsondanOku(Json(il: "istanbul")).Uyuyor(v, false));
        Assert.False(AramaFiltresi.JsondanOku(Json(il: "İstan")).Uyuyor(v, false));
    }

    [Theory]
    [InlineData("yok", false, true, false)]
    [InlineData("", true, true, true)]
    [InlineData("Yasiyor", true, true, false)]
    [InlineData("VefatEtti", false, false, true)]
    [InlineData("Hepsi", false, true, true)]
    public void Filtre_Durum(string durum, bool vefatDugmesi, bool yasayan, bool olen)
    {
        var f = AramaFiltresi.JsondanOku(Json(durum: durum));
        Vatandas vefat = Kisi(80); vefat.OlumTarihi = DateTime.Today.AddDays(-1);
        Assert.Equal(yasayan, f.Uyuyor(Kisi(30), vefatDugmesi));
        Assert.Equal(olen, f.Uyuyor(vefat, vefatDugmesi));
    }

    [Fact]
    public void Json_HicOlcutYoksa_BosFiltre()
    {
        var f = AramaFiltresi.JsondanOku(Json(anlasilmayan: "en zengin"));
        Assert.True(f.BosMu);
        Assert.Equal("en zengin", f.Anlasilmayan);
    }

    [Theory]
    [InlineData("")]
    [InlineData("merhaba")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("null")]
    public void Json_Bozuksa_AnlasilirHata(string json) =>
        Assert.Throws<YapayZekaHatasi>(() => AramaFiltresi.JsondanOku(json));

    [Fact]
    public void Json_TanimsizDegerVeSacmaYas_Reddedilir()
    {
        Assert.Throws<YapayZekaHatasi>(() => AramaFiltresi.JsondanOku(Json("1")));
        Assert.Throws<YapayZekaHatasi>(() => AramaFiltresi.JsondanOku(Json(medeni: ["Nisanli"])));
        Assert.Throws<YapayZekaHatasi>(() => AramaFiltresi.JsondanOku(Json(enAz: 60, enCok: 20)));
        Assert.Throws<YapayZekaHatasi>(() => AramaFiltresi.JsondanOku(Json(enAz: 999)));
    }

    // ---------- Gemini bağlantısı (sahte sunucu) ----------

    /// <summary>Her isteğe sırayla verilen cevabı döner; kod 0 ise hiç cevap vermez.</summary>
    private sealed class SahteSunucu(params (int Kod, string Govde)[] cevaplar) : HttpMessageHandler
    {
        public readonly List<JsonElement> Istekler = new();
        public readonly List<string> Adresler = new();
        public string? Anahtar;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            var (kod, govde) = cevaplar[Istekler.Count];
            Adresler.Add(istek.RequestUri!.ToString());
            Anahtar = istek.Headers.GetValues("x-goog-api-key").Single();
            Istekler.Add(JsonDocument.Parse(await istek.Content!.ReadAsStringAsync(iptal)).RootElement);
            if (kod == 0) await Task.Delay(Timeout.Infinite, iptal);
            return new HttpResponseMessage((HttpStatusCode)kod) { Content = new StringContent(govde, Encoding.UTF8, "application/json") };
        }
    }

    private const string Hata = """{"error":{"message":"deneme aciklamasi","code":"x"}}""";

    private static GeminiAramaCevirici Cevirici(HttpMessageHandler sunucu, string? anahtar = "test-anahtari", int sureMs = 5000) =>
        new(new HttpClient(sunucu), () => anahtar, TimeSpan.FromMilliseconds(sureMs), TimeSpan.FromMilliseconds(sureMs));

    private static string Cevap(string metin, string durum = "completed") => JsonSerializer.Serialize(new
    {
        status = durum,
        steps = new object[]
        {
            new { type = "thought", signature = "x" },
            new { type = "model_output", content = new[] { new { type = "text", text = metin } } }
        }
    });

    private static string Model(JsonElement istek) => istek.GetProperty("model").GetString()!;

    [Fact]
    public async Task Gemini_CevabiFiltreyeCevirir_YalnizCumleyiGonderir()
    {
        var sunucu = new SahteSunucu((200, Cevap(Json("Kadin", ["Evli", "Dul"], enAz: 60, il: "Elazığ"))));
        AramaFiltresi f = await Cevirici(sunucu).CevirAsync("  Elazığ'da  yaşayan 60 yaş üstü evli veya dul kadınlar ");

        Assert.Equal(60, f.EnAzYas);
        Assert.Equal([MedeniHal.Evli, MedeniHal.Dul], f.MedeniHaller);
        JsonElement istek = Assert.Single(sunucu.Istekler);
        Assert.Equal(GeminiAramaCevirici.AnaModel, Model(istek));
        Assert.Equal("Elazığ'da yaşayan 60 yaş üstü evli veya dul kadınlar", istek.GetProperty("input").GetString());
        Assert.False(istek.GetProperty("store").GetBoolean());
        JsonElement sema = istek.GetProperty("response_format").GetProperty("schema");
        Assert.Equal(sema.GetProperty("properties").EnumerateObject().Count(), sema.GetProperty("required").GetArrayLength());
        Assert.Equal("test-anahtari", sunucu.Anahtar);
        Assert.DoesNotContain("test-anahtari", sunucu.Adresler[0]);
    }

    [Theory]
    [InlineData(503)]
    [InlineData(500)]
    [InlineData(429)]
    [InlineData(0)]
    public async Task Gemini_AnaModelYogunsa_YedekModelleDevamEder(int kod)
    {
        var sunucu = new SahteSunucu((kod, Hata), (200, Cevap(Json("Erkek"))));
        AramaFiltresi f = await Cevirici(sunucu, sureMs: kod == 0 ? 300 : 5000).CevirAsync("erkekler");
        Assert.Equal(Cinsiyet.Erkek, f.Cinsiyet);
        Assert.Equal([GeminiAramaCevirici.AnaModel, GeminiAramaCevirici.YedekModel], sunucu.Istekler.Select(Model));
    }

    [Theory]
    [InlineData(503, "yoğun")]
    [InlineData(429, "sınırına")]
    [InlineData(0, "zamanında")]
    public async Task Gemini_IkiModelDeCevapVermezse_AnlasilirHata(int kod, string beklenen)
    {
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() =>
            Cevirici(new SahteSunucu((kod, Hata), (kod, Hata)), sureMs: kod == 0 ? 200 : 5000).CevirAsync("kadınlar"));
        Assert.Contains(beklenen, ex.Message);
    }

    [Theory]
    [InlineData(400, Hata, "deneme aciklamasi")]
    [InlineData(401, "[" + Hata + "]", "GEMINI_API_KEY")]
    [InlineData(403, "[" + Hata + "]", "deneme aciklamasi")]
    [InlineData(404, "bozuk", "HTTP 404")]
    public async Task Gemini_KaliciHatada_YenidenDenemez(int kod, string govde, string beklenen)
    {
        var sunucu = new SahteSunucu((kod, govde));
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu).CevirAsync("evli kadınlar"));
        Assert.Contains(beklenen, ex.Message);
        Assert.DoesNotContain("test-anahtari", ex.Message);
        Assert.Single(sunucu.Istekler);
    }

    [Fact]
    public async Task Gemini_TamamlanmayanVeyaBozukCevap_Kullanilmaz()
    {
        foreach (string govde in new[] { Cevap(Json("Kadin"), "incomplete"), Cevap(Json("Kadin"), "failed"), Cevap(""), "{}", "[]", "bozuk",
                                         """{"status":"completed","steps":[]}""" })
            await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(new SahteSunucu((200, govde))).CevirAsync("kadınlar"));
    }

    private sealed class KopukInternet : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage i, CancellationToken c) =>
            throw new HttpRequestException("bağlantı yok");
    }

    [Fact]
    public async Task Gemini_InternetYoksa_AnlasilirHata()
    {
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(new KopukInternet()).CevirAsync("kadınlar"));
        Assert.Contains("İnternet", ex.Message);
    }

    [Fact]
    public async Task Gemini_KullaniciVazgecerse_IptalOlarakKalir_YedekDenenmez()
    {
        var sunucu = new SahteSunucu((0, ""), (200, Cevap(Json())));
        using var iptal = new CancellationTokenSource(100);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Cevirici(sunucu).CevirAsync("kadınlar", iptal.Token));
        Assert.Single(sunucu.Istekler);
    }

    [Theory]
    [InlineData("   ", "k")]
    [InlineData("10000000146 numaralı kişi", "k")]
    [InlineData("kadınlar", null)]
    [InlineData("kadınlar", " ")]
    [InlineData("kadınlar", "iki parça")]
    public async Task Gemini_BosCumleTcNoVeyaAnahtarsiz_InterneteCikmaz(string cumle, string? anahtar)
    {
        var sunucu = new SahteSunucu();
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu, anahtar).CevirAsync(cumle));
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu, anahtar).CevirAsync(new string('a', 301)));
        Assert.Empty(sunucu.Istekler);
    }
}
