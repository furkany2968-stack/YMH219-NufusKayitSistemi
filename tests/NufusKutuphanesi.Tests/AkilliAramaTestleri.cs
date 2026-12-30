using System.Net;
using System.Text;
using System.Text.Json;
using Anthropic;
using Nufus.AkilliArama;
using Nufus.Hatalar;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class AkilliAramaTestleri
{
    private static string Json(string cinsiyet = "", string[]? medeni = null, int enAz = -1, int enCok = -1,
        string il = "", string kan = "", string durum = "", string anlasilmayan = "") => JsonSerializer.Serialize(new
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
    [InlineData("", false, true, false)]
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

    // ---------- Claude bağlantısı (gerçek SDK, sahte sunucu) ----------

    private sealed class SahteSunucu(HttpStatusCode kod, string govde) : HttpMessageHandler
    {
        public string? Istek;
        public int Sayi;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            Sayi++;
            Istek = await istek.Content!.ReadAsStringAsync(iptal);
            return new HttpResponseMessage(kod) { Content = new StringContent(govde, Encoding.UTF8, "application/json") };
        }
    }

    private static ClaudeAramaCevirici Cevirici(HttpMessageHandler sunucu) =>
        new(new AnthropicClient { ApiKey = "test-anahtari", HttpClient = new HttpClient(sunucu), MaxRetries = 0 });

    private static string Cevap(string metin, string neden = "end_turn") => JsonSerializer.Serialize(new
    {
        id = "msg_1", type = "message", role = "assistant", model = ClaudeAramaCevirici.Model,
        content = new object[] { new { type = "thinking", thinking = "", signature = "x" }, new { type = "text", text = metin } },
        stop_reason = neden, stop_sequence = (string?)null,
        usage = new { input_tokens = 1, output_tokens = 1 }
    });

    [Fact]
    public async Task Claude_CevabiFiltreyeCevirir_YalnizCumleyiGonderir()
    {
        var sunucu = new SahteSunucu(HttpStatusCode.OK, Cevap(Json("Kadin", ["Evli", "Dul"], enAz: 60, il: "Elazığ")));
        AramaFiltresi f = await Cevirici(sunucu).CevirAsync("  Elazığ'da  yaşayan 60 yaş üstü evli veya dul kadınlar ");

        Assert.Equal(60, f.EnAzYas);
        Assert.Equal([MedeniHal.Evli, MedeniHal.Dul], f.MedeniHaller);

        JsonElement istek = JsonDocument.Parse(sunucu.Istek!).RootElement;
        Assert.Equal("claude-opus-5-6", istek.GetProperty("model").GetString());
        JsonElement mesaj = Assert.Single(istek.GetProperty("messages").EnumerateArray());
        Assert.Contains("evli veya dul kadınlar", mesaj.GetProperty("content").ToString());
        Assert.Equal("default", istek.GetProperty("fallbacks").GetString());
        JsonElement bicim = istek.GetProperty("output_config").GetProperty("format");
        Assert.Equal("json_schema", bicim.GetProperty("type").GetString());
        JsonElement sema = bicim.GetProperty("schema");
        Assert.False(sema.GetProperty("additionalProperties").GetBoolean());
        Assert.Equal(sema.GetProperty("properties").EnumerateObject().Count(), sema.GetProperty("required").GetArrayLength());
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "ANTHROPIC_API_KEY")]
    [InlineData(HttpStatusCode.Forbidden, "izni yok")]
    [InlineData(HttpStatusCode.TooManyRequests, "Kullanım sınırı")]
    [InlineData(HttpStatusCode.InternalServerError, "cevap vermiyor")]
    [InlineData((HttpStatusCode)529, "cevap vermiyor")]
    [InlineData(HttpStatusCode.BadRequest, "HTTP 400")]
    public async Task Claude_HataKodlari_TurkceMesajVerir(HttpStatusCode kod, string beklenen)
    {
        var sunucu = new SahteSunucu(kod, """{"type":"error","error":{"type":"api_error","message":"deneme"}}""");
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu).CevirAsync("evli kadınlar"));
        Assert.Contains(beklenen, ex.Message);
        Assert.DoesNotContain("test-anahtari", ex.Message);
    }

    [Theory]
    [InlineData("refusal")]
    [InlineData("max_tokens")]
    [InlineData("schema_enforcement_failed")]
    public async Task Claude_TamamlanmayanCevap_Kullanilmaz(string neden)
    {
        var sunucu = new SahteSunucu(HttpStatusCode.OK, Cevap(Json("Kadin"), neden));
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu).CevirAsync("kadınlar"));
    }

    [Fact]
    public async Task Claude_AnahtarTanimliDegilse_NeYapilacaginiSoyler()
    {
        var sunucu = new SahteSunucu(HttpStatusCode.Unauthorized, """{"type":"error","error":{"type":"authentication_error","message":"x"}}""");
        var cevirici = new ClaudeAramaCevirici(new AnthropicClient { ApiKey = null, AuthToken = null, HttpClient = new HttpClient(sunucu), MaxRetries = 0 });
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() => cevirici.CevirAsync("kadınlar"));
        Assert.Contains("ANTHROPIC_API_KEY", ex.Message);
    }

    private sealed class KopukInternet : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage i, CancellationToken c) =>
            throw new HttpRequestException("bağlantı yok");
    }

    private sealed class CevapsizSunucu : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage i, CancellationToken c)
        {
            await Task.Delay(Timeout.Infinite, c);
            return null!;
        }
    }

    [Fact]
    public async Task Claude_InternetYoksa_AnlasilirHata()
    {
        var ex = await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(new KopukInternet()).CevirAsync("kadınlar"));
        Assert.Contains("İnternet", ex.Message);
    }

    [Fact]
    public async Task Claude_ZamanAsimi_HataVerir_KullaniciIptali_IptalOlarakKalir()
    {
        var yavas = new ClaudeAramaCevirici(new AnthropicClient
        {
            ApiKey = "x", HttpClient = new HttpClient(new CevapsizSunucu()), MaxRetries = 0, Timeout = TimeSpan.FromMilliseconds(200)
        });
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => yavas.CevirAsync("kadınlar"));

        using var iptal = new CancellationTokenSource(50);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Cevirici(new CevapsizSunucu()).CevirAsync("kadınlar", iptal.Token));
    }

    [Theory]
    [InlineData("   ")]
    [InlineData("10000000146 numaralı kişi")]
    public async Task Claude_BosCumleVeyaTcNo_InterneteGonderilmez(string cumle)
    {
        var sunucu = new SahteSunucu(HttpStatusCode.OK, Cevap(Json()));
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu).CevirAsync(cumle));
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => Cevirici(sunucu).CevirAsync(new string('a', 301)));
        Assert.Equal(0, sunucu.Sayi);
    }
}
