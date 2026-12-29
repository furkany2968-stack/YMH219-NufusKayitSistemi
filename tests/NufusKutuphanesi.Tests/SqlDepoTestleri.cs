using Nufus;
using Nufus.Gunluk;
using Nufus.Islemler;
using Nufus.Modeller;
using Nufus.Veri;

namespace NufusKutuphanesi.Tests;

/// <summary>SQL Server deposu testleri. Her test kendi geçici veritabanında çalışır.</summary>
public class SqlDepoTestleri : IDisposable
{
    private readonly SqlTestVeritabani db = new SqlTestVeritabani();

    public void Dispose() => db.Dispose();

    [Fact]
    public void Sunucu_Erisilebilir()
    {
        var hata = Record.Exception(() => new SqlVeriDeposu(db.Sunucu, db.Ad).BaglantiyiDene());
        Assert.Null(hata);
    }

    [Fact]
    public void Sunucu_YoksaAnlasilirHataVerir()
    {
        var hata = Assert.Throws<Nufus.Hatalar.VeritabaniHatasi>(
            () => new SqlVeriDeposu(@".\OLMAYAN_ORNEK", db.Ad).BaglantiyiDene());
        Assert.Contains("bağlanılamadı", hata.Message);
    }
}

public class SqlDepoKayitTestleri : IDisposable
{
    private readonly SqlTestVeritabani db = new SqlTestVeritabani();
    private readonly string klasor = Path.Combine(Path.GetTempPath(), "NufusSqlTest_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        db.Dispose();
        if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
    }

    private SqlVeriDeposu YeniDepo()
    {
        var d = new SqlVeriDeposu(db.Sunucu, db.Ad);
        d.SemayiHazirla();
        return d;
    }

    /// <summary>Başka bir depo nesnesiyle (önbelleksiz) diskten okur.</summary>
    private NufusMudurlugu YenidenYukle(Gunlukcu? g = null) => new SqlVeriDeposu(db.Sunucu, db.Ad).Yukle(g);

    private static void AyniOlmali(NufusMudurlugu beklenen, NufusMudurlugu gercek)
    {
        Assert.Equal(beklenen.VatandasSayisi, gercek.VatandasSayisi);
        foreach (Vatandas v in beklenen.Vatandaslar)
            Assert.Equal(KayitDonusturucu.VatandasAlanlari(v), KayitDonusturucu.VatandasAlanlari(gercek[v.Tc.Deger]));
        Assert.Equal(beklenen.Personeller.Select(p => $"{p.KullaniciAdi}|{p.Ad}|{p.Soyad}|{p.Yetki}|{p.SifreOzeti}"),
                     gercek.Personeller.Select(p => $"{p.KullaniciAdi}|{p.Ad}|{p.Soyad}|{p.Yetki}|{p.SifreOzeti}"));
        Assert.Equal(beklenen.IslemKayitlari.Select(k => $"{k.Tarih:yyyy-MM-dd HH:mm:ss}|{k.Tur}|{k.Tc}|{k.Aciklama}|{k.Personel}"),
                     gercek.IslemKayitlari.Select(k => $"{k.Tarih:yyyy-MM-dd HH:mm:ss}|{k.Tur}|{k.Tc}|{k.Aciklama}|{k.Personel}"));
    }

    [Fact]
    public void Semayi_Hazirla_TablolariOlusturur()
    {
        SqlVeriDeposu d = YeniDepo();
        d.SemayiHazirla();   // ikinci çağrı hata vermemeli
        Assert.Equal(3, Convert.ToInt32(db.Calistir(
            "SELECT COUNT(*) FROM sys.tables WHERE name IN ('Vatandaslar','Personeller','IslemKayitlari')")));
        Assert.False(d.VeriVarMi());
    }

    [Fact]
    public void Kaydet_SonraYukle_AyniVeri()
    {
        NufusMudurlugu m = new SahteVeriUretici(11).Uret(20);
        Vatandas yasayan = m.Vatandaslar.First(v => v.YasiyorMu);
        m.IslemYap(new AdresDegisikligiIslemi(yasayan.Tc.Deger, new Adres("Malatya", "Battalgazi", "Yeni", "No: 9")), m.Personeller[0]);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        Assert.True(d.VeriVarMi());
        AyniOlmali(m, YenidenYukle());
    }

    [Fact]
    public void Kaydet_OzelKarakterler_AynenSaklanir()
    {
        NufusMudurlugu m = new SahteVeriUretici(12).Uret(5);
        Vatandas v = m.Vatandaslar.First(x => x.YasiyorMu);
        string detay = "O'Brien Sok. No: 1 -- DROP TABLE Vatandaslar";
        m.IslemYap(new AdresDegisikligiIslemi(v.Tc.Deger, new Adres("İzmir", "Karşıyaka", "Işıklar", detay)), m.Personeller[0]);
        v.Meslek = "Işık Öğretmeni";
        YeniDepo().Kaydet(m);
        Vatandas okunan = YenidenYukle()[v.Tc.Deger];
        Assert.Equal(v.Adres.Detay, okunan.Adres.Detay);
        Assert.Equal("Işıklar", okunan.Adres.Mahalle);
        Assert.Equal("Işık Öğretmeni", okunan.Meslek);
        Assert.Equal(m.VatandasSayisi, Convert.ToInt32(db.Calistir("SELECT COUNT(*) FROM Vatandaslar")));
    }

    [Fact]
    public void Kaydet_EnUzunAlanlar_AynenSaklanir()
    {
        NufusMudurlugu m = new SahteVeriUretici(18).Uret(5);
        Vatandas v = m.Vatandaslar.First(x => x.YasiyorMu);
        var uzun = new Adres(new string('a', 40), new string('b', 40), new string('c', 60), new string('d', 250));
        m.IslemYap(new AdresDegisikligiIslemi(v.Tc.Deger, uzun), m.Personeller[0]);
        v.Meslek = new string('m', 100);
        v.DogumYeri = new string('y', 60);
        YeniDepo().Kaydet(m);
        NufusMudurlugu y = YenidenYukle();
        Assert.Equal(v.Adres.Anahtar, y[v.Tc.Deger].Adres.Anahtar);
        Assert.Equal(v.Meslek, y[v.Tc.Deger].Meslek);
        Assert.Equal(v.DogumYeri, y[v.Tc.Deger].DogumYeri);
        // İşlem açıklaması iki tam adres içerir; kesilmeden saklanmalı.
        Assert.Equal(m.IslemKayitlari.Last().Aciklama, y.IslemKayitlari.Last().Aciklama);
    }

    [Fact]
    public void IkinciKaydet_YalnizDegisenleriYazar()
    {
        NufusMudurlugu m = new SahteVeriUretici(13).Uret(20);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        Vatandas v = m.Vatandaslar.First(x => x.YasiyorMu);
        m.IslemYap(new AdresDegisikligiIslemi(v.Tc.Deger, new Adres("Bursa", "Nilüfer", "Merkez", "No: 3")), m.Personeller[0]);
        d.Kaydet(m);
        Assert.Equal(2, d.SonKayittaYazilanSatir);   // 1 vatandaş + 1 işlem kaydı
        AyniOlmali(m, YenidenYukle());
    }

    [Fact]
    public void Kaydet_YeniEvliCift_IliskilerYazilir()
    {
        NufusMudurlugu m = new SahteVeriUretici(14).Uret(5);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        Personel memur = m.Personeller[0];
        Vatandas erkek = m.VatandasEkle("Emre", "Tan", Cinsiyet.Erkek, new DateTime(1995, 1, 1), Ornek.Adres("No: 1"), memur);
        Vatandas kadin = m.VatandasEkle("Elif", "Su", Cinsiyet.Kadin, new DateTime(1996, 1, 1), Ornek.Adres("No: 2"), memur);
        m.IslemYap(new EvlilikIslemi(erkek.Tc.Deger, kadin.Tc.Deger, DateTime.Today), memur);
        d.Kaydet(m);
        NufusMudurlugu y = YenidenYukle();
        Assert.Equal(erkek.Tc, y.Es(y[kadin.Tc.Deger])!.Tc);
        Assert.Equal(kadin.Tc, y.Es(y[erkek.Tc.Deger])!.Tc);
        AyniOlmali(m, y);
    }

    [Fact]
    public void Kaydet_SilinenKisi_Silinir()
    {
        NufusMudurlugu m = new SahteVeriUretici(15).Uret(5);
        Personel mudur = m.Personeller.First(p => p.Yetki == Yetki.Mudur);
        Vatandas yeni = m.VatandasEkle("Can", "Er", Cinsiyet.Erkek, new DateTime(1990, 1, 1), Ornek.Adres(), mudur);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        m.Sil(yeni.Tc.Deger, mudur);
        d.Kaydet(m);
        Assert.Null(YenidenYukle().Bul(yeni.Tc.Deger));
    }

    [Fact]
    public void Kaydet_YeniMudurluk_TumVeriyiDegistirir()
    {
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(new SahteVeriUretici(16).Uret(10));
        NufusMudurlugu b = new SahteVeriUretici(17).Uret(8);
        d.Kaydet(b);
        AyniOlmali(b, YenidenYukle());
    }

    [Fact]
    public void Kaydet_BasarisizOlunca_SonrakiKayitFarkiYazar()
    {
        NufusMudurlugu m = new SahteVeriUretici(18).Uret(10);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        Vatandas v = m.Vatandaslar.First(x => x.YasiyorMu);
        m.IslemYap(new AdresDegisikligiIslemi(v.Tc.Deger, new Adres("Antalya", "Muratpaşa", "Merkez", "No: 5")), m.Personeller[0]);

        db.MasterdaCalistir($"ALTER DATABASE [{db.Ad}] SET OFFLINE WITH ROLLBACK IMMEDIATE");
        Microsoft.Data.SqlClient.SqlConnection.ClearAllPools();
        Assert.Throws<Nufus.Hatalar.VeritabaniHatasi>(() => d.Kaydet(m));

        db.MasterdaCalistir($"ALTER DATABASE [{db.Ad}] SET ONLINE");
        Microsoft.Data.SqlClient.SqlConnection.ClearAllPools();
        d.Kaydet(m);
        AyniOlmali(m, YenidenYukle());
    }

    [Fact]
    public void Kaydet_HataOlursaHicbirSeyYazilmaz()
    {
        NufusMudurlugu m = new SahteVeriUretici(19).Uret(10);
        SqlVeriDeposu d = YeniDepo();
        d.Kaydet(m);
        var yasayanlar = m.Vatandaslar.Where(x => x.YasiyorMu).Take(2).ToList();
        string eskiDetay = yasayanlar[0].Adres.Detay;
        m.IslemYap(new AdresDegisikligiIslemi(yasayanlar[0].Tc.Deger, new Adres("Konya", "Selçuklu", "Merkez", "No: 77")), m.Personeller[0]);
        yasayanlar[1].AnneTc = TcKimlik.Uret(new Random(999)).Deger;   // var olmayan kişi → foreign key hatası
        Assert.Throws<Nufus.Hatalar.VeritabaniHatasi>(() => d.Kaydet(m));
        NufusMudurlugu y = YenidenYukle();
        Assert.Equal(eskiDetay, y[yasayanlar[0].Tc.Deger].Adres.Detay);   // geri alındı
        Assert.Equal(m.IslemKayitlari.Count - 1, y.IslemKayitlari.Count);
    }

    [Fact]
    public void Yukle_BozukSatiriAtlar()
    {
        NufusMudurlugu m = new SahteVeriUretici(20).Uret(5);
        YeniDepo().Kaydet(m);
        string ornekTc = m.Vatandaslar[0].Tc.Deger;
        db.Calistir($@"SELECT * INTO #t FROM Vatandaslar WHERE Tc = '{ornekTc}';
                      UPDATE #t SET Tc = '12345678901', AnneTc = NULL, BabaTc = NULL, EsTc = NULL;
                      INSERT INTO Vatandaslar SELECT * FROM #t;");
        var g = new Gunlukcu(klasor);
        NufusMudurlugu y = YenidenYukle(g);
        Assert.Equal(m.VatandasSayisi, y.VatandasSayisi);
        Assert.Contains(g.Oku(), k => k.Seviye == "UYARI" && k.Mesaj.Contains("12345678901"));
    }

    /// <summary>Önceki sürümün veritabanı: sütun 64 karakter, özet SHA-256. Veri kaybolmadan yeni özete geçmeli.</summary>
    [Fact]
    public void EskiVeritabani_SutunGenisler_GiristeOzetYenilenir()
    {
        SqlVeriDeposu ilk = YeniDepo();
        db.Calistir("ALTER TABLE dbo.Personeller ALTER COLUMN SifreOzeti varchar(64) NOT NULL; " +
                    "INSERT INTO dbo.Personeller VALUES (N'mudur', N'Veli', N'AK', N'Mudur', '" +
                    GuvenlikTestleri.EskiOzet("Gizli123") + "'); SELECT 1");

        SqlVeriDeposu d = YeniDepo();
        NufusMudurlugu m = d.Yukle();
        Assert.NotNull(m.GirisYap("mudur", "Gizli123"));
        d.Kaydet(m);

        NufusMudurlugu y = YenidenYukle();
        Assert.StartsWith("PBKDF2-SHA256$", y.Personeller[0].SifreOzeti);
        Assert.NotNull(y.GirisYap("mudur", "Gizli123"));
    }

    [Fact]
    public void Sema_EksikSutun_AcikHataVerir()
    {
        YeniDepo();
        db.Calistir("ALTER TABLE Vatandaslar DROP COLUMN Eposta");
        var hata = Assert.Throws<Nufus.Hatalar.VeritabaniHatasi>(() => new SqlVeriDeposu(db.Sunucu, db.Ad).SemayiHazirla());
        Assert.Contains("uyumsuz", hata.Message);
    }
}

public class SemaDosyasiTestleri
{
    [Fact]
    public void SemaDosyasi_KodlaAyni()
    {
        // Rapor için docs/veritabani/sema.sql, programın çalıştırdığı şemanın aynısı olmalı.
        string? klasor = AppContext.BaseDirectory;
        while (klasor != null && !File.Exists(Path.Combine(klasor, "NufusKayitSistemi.sln")))
            klasor = Path.GetDirectoryName(klasor);
        Assert.NotNull(klasor);
        string dosya = File.ReadAllText(Path.Combine(klasor!, "docs", "veritabani", "sema.sql"));
        static string Sade(string s) => string.Join(" ", s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        Assert.Contains(Sade(SqlVeriDeposu.TabloSemasi), Sade(dosya));
    }
}

public class VeriAktariciTestleri : IDisposable
{
    private readonly SqlTestVeritabani db = new SqlTestVeritabani();
    private readonly string klasor = Path.Combine(Path.GetTempPath(), "NufusAktar_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        db.Dispose();
        if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
    }

    private SqlVeriDeposu SqlDepo()
    {
        var d = new SqlVeriDeposu(db.Sunucu, db.Ad);
        d.SemayiHazirla();
        return d;
    }

    [Fact]
    public void CsvdenAktar_TumVeriAktarilir()
    {
        NufusMudurlugu m = new SahteVeriUretici(21).Uret(15);
        m.IslemYap(new AdresDegisikligiIslemi(m.Vatandaslar.First(v => v.YasiyorMu).Tc.Deger, Ornek.Adres("No: 4")), m.Personeller[0]);
        var csv = new CsvVeriDeposu(klasor);
        csv.Kaydet(m);

        SqlVeriDeposu sql = SqlDepo();
        NufusMudurlugu aktarilan = VeriAktarici.CsvdenAktar(csv, sql);

        NufusMudurlugu y = new SqlVeriDeposu(db.Sunucu, db.Ad).Yukle();
        Assert.Equal(m.VatandasSayisi, y.VatandasSayisi);
        Assert.Equal(m.Personeller.Count, y.Personeller.Count);
        Assert.Equal(m.IslemKayitlari.Count, y.IslemKayitlari.Count);
        Assert.Equal(m.VatandasSayisi, aktarilan.VatandasSayisi);
        Assert.False(csv.VeriVarMi());   // CSV dosyaları .aktarildi oldu, bir daha aktarılmaz
        Assert.True(File.Exists(Path.Combine(klasor, CsvVeriDeposu.VatandasDosyasi + ".aktarildi")));
    }

    /// <summary>Dışa aktarılan CSV'de şifre yoktur; aktarılsaydı kimsenin giriş yapamadığı bir veritabanı oluşurdu.</summary>
    [Fact]
    public void CsvdenAktar_PersonelYoksa_HataVerirVeHicbirSeyYazmaz()
    {
        var csv = new CsvVeriDeposu(klasor);
        csv.DisaAktar(new SahteVeriUretici(24).Uret(5));
        SqlVeriDeposu sql = SqlDepo();
        Assert.Throws<Nufus.Hatalar.VeritabaniHatasi>(() => VeriAktarici.CsvdenAktar(csv, sql));
        Assert.False(sql.VeriVarMi());
        Assert.True(csv.VeriVarMi());   // dosyalar yerinde kalır
    }

    [Fact]
    public void CsvdenAktar_SutunaSigmayanSatirAtlanirAktarimSurer()
    {
        NufusMudurlugu m = new SahteVeriUretici(23).Uret(10);
        var csv = new CsvVeriDeposu(klasor);
        csv.Kaydet(m);
        string yol = Path.Combine(klasor, CsvVeriDeposu.VatandasDosyasi);
        string[] satirlar = File.ReadAllLines(yol);
        string[] alanlar = satirlar[1].Split(';');
        alanlar[15] = new string('c', 61);   // Mahalle: sütun 60 karakter
        satirlar[1] = string.Join(";", alanlar);
        File.WriteAllLines(yol, satirlar);

        var g = new Gunlukcu(klasor);
        VeriAktarici.CsvdenAktar(csv, SqlDepo(), g);

        NufusMudurlugu y = new SqlVeriDeposu(db.Sunucu, db.Ad).Yukle();
        Assert.Equal(m.VatandasSayisi - 1, y.VatandasSayisi);
        Assert.Null(y.Bul(alanlar[0]));
        Assert.Contains(g.Oku(), k => k.Seviye == "UYARI");
    }

    [Fact]
    public void CsvdenAktar_KopukIliskiBosaltilir()
    {
        NufusMudurlugu m = new SahteVeriUretici(22).Uret(10);
        Vatandas v = m.Vatandaslar.First(x => x.AnneTc == null);
        string olmayan = TcKimlik.Uret(new Random(555)).Deger;
        v.AnneTc = olmayan;
        var csv = new CsvVeriDeposu(klasor);
        csv.Kaydet(m);
        // Var olmayan personelin işlem kaydı (elle eklenmiş satır).
        File.AppendAllText(Path.Combine(klasor, CsvVeriDeposu.IslemDosyasi),
            $"2026-01-01 10:00:00;Dogum;{v.Tc.Deger};Elle eklenmiş kayıt;silinmis_personel{Environment.NewLine}");

        var g = new Gunlukcu(klasor);
        VeriAktarici.CsvdenAktar(csv, SqlDepo(), g);

        NufusMudurlugu y = new SqlVeriDeposu(db.Sunucu, db.Ad).Yukle();
        Assert.Null(y[v.Tc.Deger].AnneTc);
        Assert.Equal(m.VatandasSayisi, y.VatandasSayisi);
        Assert.DoesNotContain(y.IslemKayitlari, k => k.Personel == "silinmis_personel");
        Assert.Contains(g.Oku(), k => k.Seviye == "UYARI" && k.Mesaj.Contains(olmayan));
        Assert.Contains(g.Oku(), k => k.Seviye == "UYARI" && k.Mesaj.Contains("silinmis_personel"));
    }
}
