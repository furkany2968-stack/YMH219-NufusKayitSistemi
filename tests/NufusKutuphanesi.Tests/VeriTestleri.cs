using Nufus;
using Nufus.Belgeler;
using Nufus.Gunluk;
using Nufus.Islemler;
using Nufus.Modeller;
using Nufus.Veri;
using Nufus.Yardimcilar;
using IslemKaydi = Nufus.Islemler.Kayit;   // Hafta 7: iki "Kayit" sınıfı çakışır

namespace NufusKutuphanesi.Tests;

public class VeriTestleri : IDisposable
{
    private readonly string klasor = Path.Combine(Path.GetTempPath(), "NufusTest_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
    }

    // ---------- CSV kalıcılığı ----------

    [Fact]
    public void Kaydet_SonraYukle_AyniVeri()
    {
        NufusMudurlugu m = new SahteVeriUretici(11).Uret(20);
        Personel memur = m.Personeller[0];
        Vatandas yasayan = m.Vatandaslar.First(v => v.YasiyorMu);
        m.IslemYap(new AdresDegisikligiIslemi(yasayan.Tc.Deger, new Adres("Malatya", "Battalgazi", "Yeni", "No: 9; Kat 2")), memur);
        var depo = new CsvVeriDeposu(klasor);

        depo.Kaydet(m);
        NufusMudurlugu y = depo.Yukle();

        Assert.True(depo.VeriVarMi());
        Assert.Equal(m.VatandasSayisi, y.VatandasSayisi);
        foreach (Vatandas a in m.Vatandaslar)
        {
            Vatandas b = y[a.Tc];
            Assert.Equal(a.Ad, b.Ad);
            Assert.Equal(a.Soyad, b.Soyad);
            Assert.Equal(a.Cinsiyet, b.Cinsiyet);
            Assert.Equal(a.DogumTarihi, b.DogumTarihi);
            Assert.Equal(a.DogumYeri, b.DogumYeri);
            Assert.Equal(a.AnneTc, b.AnneTc);
            Assert.Equal(a.BabaTc, b.BabaTc);
            Assert.Equal(a.EsTc, b.EsTc);
            Assert.Equal(a.MedeniHal, b.MedeniHal);
            Assert.Equal(a.KanGrubu, b.KanGrubu);
            Assert.Equal(a.Meslek, b.Meslek);
            Assert.Equal(a.KizlikSoyadi, b.KizlikSoyadi);
            Assert.Equal(a.Adres.Anahtar, b.Adres.Anahtar);
            Assert.Equal(a.OlumTarihi, b.OlumTarihi);
            Assert.Equal(a.Telefon, b.Telefon);
            Assert.Equal(a.Eposta, b.Eposta);
        }
        Assert.Equal(m.Personeller.Count, y.Personeller.Count);
        Assert.NotNull(y.GirisYap("memur", SahteVeriUretici.MemurSifresi));
        Assert.Equal(m.IslemKayitlari.Count, y.IslemKayitlari.Count);
        IslemKaydi son = y.IslemKayitlari[^1];
        Assert.Equal(IslemTuru.AdresDegisikligi, son.Tur);
        Assert.Equal(yasayan.Tc.Deger, son.Tc);
        Assert.Equal(m.IslemKayitlari[^1].Aciklama, son.Aciklama);
        Assert.Equal("No: 9, Kat 2", y[yasayan.Tc].Adres.Detay);
    }

    [Fact]
    public void Kaydet_GeciciDosyaKalmaz_IkinciKayitUzerineYazar()
    {
        NufusMudurlugu m = new SahteVeriUretici(2).Uret(5);
        var depo = new CsvVeriDeposu(klasor);
        depo.Kaydet(m);
        depo.Kaydet(m);
        Assert.Empty(Directory.GetFiles(klasor, "*.tmp"));
        Assert.Equal(m.VatandasSayisi, depo.Yukle().VatandasSayisi);
    }

    [Fact]
    public void VeriVarMi_BosKlasor_False()
    {
        Assert.False(new CsvVeriDeposu(klasor).VeriVarMi());
    }

    [Fact]
    public void Yukle_BozukSatiriAtlar()
    {
        Vatandas iyi = Ornek.Vatandas();
        var m = new NufusMudurlugu();
        m.VatandasEkle(iyi);
        var depo = new CsvVeriDeposu(klasor);
        depo.Kaydet(m);

        string dosya = Path.Combine(klasor, CsvVeriDeposu.VatandasDosyasi);
        File.AppendAllLines(dosya, new[]
        {
            "abc;def",                                                            // eksik alan
            "12345678901;Ali;Kaya;Erkek;1990-01-01;;;;;Bekar;Bilinmiyor;;;Elazığ;Merkez;Yeni;No 1;;;", // geçersiz TC
            "",                                                                   // boş satır
            File.ReadAllLines(dosya)[1],                                          // aynı TC ikinci kez
        });
        var gunluk = new Gunlukcu(klasor);

        NufusMudurlugu y = depo.Yukle(gunluk);

        Assert.Equal(1, y.VatandasSayisi);
        // 3 satır uyarısı + 1 "yedeklendi" özet uyarısı
        Assert.Equal(4, gunluk.Oku().Count(k => k.Seviye == "UYARI"));
        // Atlanan satırlar bir sonraki kayıtta kaybolmasın: sayılır ve orijinal dosya yedeklenir.
        Assert.Equal(3, depo.AtlananSatirSayisi);
        string yedek = dosya + ".bak";
        Assert.True(File.Exists(yedek));
        Assert.Contains("abc;def", File.ReadAllText(yedek));
    }

    [Fact]
    public void Yukle_SaglamVeri_YedekAlinmaz()
    {
        var depo = new CsvVeriDeposu(klasor);
        depo.Kaydet(new SahteVeriUretici(3).Uret(3));
        depo.Yukle();
        Assert.Equal(0, depo.AtlananSatirSayisi);
        Assert.Empty(Directory.GetFiles(klasor, "*.bak"));
    }

    [Fact]
    public void Gunluk_DosyaKilitliyse_ProgramiCokertmez()
    {
        var g = new Gunlukcu(klasor);
        g.Bilgi("ilk satır");
        using (new FileStream(g.Dosya, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var hata = Record.Exception(() => g.Bilgi("kilitliyken"));
            Assert.Null(hata);
        }
    }

    // ---------- Günlük ----------

    [Fact]
    public void Gunluk_YazOku()
    {
        var g = new Gunlukcu(klasor);
        g.Bilgi("Program başladı");
        g.Uyari("Satır atlandı | ayraç içeriyor");
        g.Hata("Bir\nhata");
        List<Nufus.Gunluk.Kayit> kayitlar = g.Oku();
        Assert.Equal(3, kayitlar.Count);
        Assert.Equal("BILGI", kayitlar[0].Seviye);
        Assert.Equal("Program başladı", kayitlar[0].Mesaj);
        Assert.Equal("Satır atlandı | ayraç içeriyor", kayitlar[1].Mesaj);
        Assert.Equal("Bir hata", kayitlar[2].Mesaj);
    }

    [Fact]
    public void Gunluk_DosyaYoksa_BosListe()
    {
        Assert.Empty(new Gunlukcu(klasor).Oku());
    }

    // ---------- Sahte veri ----------

    [Fact]
    public void SahteVeri_YeterliKisi_TumTcGecerliVeBenzersiz()
    {
        NufusMudurlugu m = new SahteVeriUretici(2026).Uret();
        Assert.InRange(m.VatandasSayisi, 400, 900);
        Assert.Equal(m.VatandasSayisi, m.Vatandaslar.Select(v => v.Tc.Deger).Distinct().Count());
        Assert.All(m.Vatandaslar, v => Assert.True(TcKimlik.GecerliMi(v.Tc.Deger)));
        Assert.Equal(2, m.Personeller.Count);
    }

    [Fact]
    public void SahteVeri_IliskilerTutarli()
    {
        NufusMudurlugu m = new SahteVeriUretici(2026).Uret();
        foreach (Vatandas v in m.Vatandaslar)
        {
            Assert.Empty(v.Dogrula());
            Vatandas? anne = m.Anne(v), baba = m.Baba(v), es = m.Es(v);
            if (v.AnneTc != null) Assert.NotNull(anne);
            if (v.BabaTc != null) Assert.NotNull(baba);
            if (anne != null)
            {
                Assert.Equal(Cinsiyet.Kadin, anne.Cinsiyet);
                Assert.True(anne.YasHesapla(v.DogumTarihi) >= 15, $"{v.TamAd()} annesi çok genç");
                Assert.True(anne.OlumTarihi == null || anne.OlumTarihi >= v.DogumTarihi);
            }
            if (baba != null)
            {
                Assert.Equal(Cinsiyet.Erkek, baba.Cinsiyet);
                Assert.True(baba.YasHesapla(v.DogumTarihi) >= 15);
            }
            if (v.EsTc != null)
            {
                Assert.NotNull(es);
                Assert.NotEqual(v.Cinsiyet, es!.Cinsiyet);
                if (v.YasiyorMu && es.YasiyorMu)
                    Assert.Equal(v.Tc.Deger, es.EsTc);
                if (v.YasiyorMu && !es.YasiyorMu)
                    Assert.Fail($"{v.TamAd()} eşi vefat etmiş ama kaydında eşi duruyor");
            }
            if (v.MedeniHal == MedeniHal.Evli && v.YasiyorMu)
                Assert.True(v.YasHesapla() >= Vatandas.ResitYasi);
        }
        Assert.Contains(m.Vatandaslar, v => !v.YasiyorMu);
        Assert.Contains(m.Vatandaslar, v => v.MedeniHal == MedeniHal.Dul);
        Assert.Contains(m.Vatandaslar, v => v.MedeniHal == MedeniHal.Bosanmis);
        Assert.Contains(m.Vatandaslar, v => v.KizlikSoyadi != null);
        Assert.Contains(m.Vatandaslar, v => m.Anne(v) != null && m.Anne(m.Anne(v)!) != null); // en az 3 kuşak
    }

    [Fact]
    public void SahteVeri_AyniTohumAyniSonuc()
    {
        var a = new SahteVeriUretici(99).Uret(30).Vatandaslar.Select(v => v.BilgiYaz()).ToList();
        var b = new SahteVeriUretici(99).Uret(30).Vatandaslar.Select(v => v.BilgiYaz()).ToList();
        Assert.Equal(a, b);
    }

    // ---------- İstatistik (Hafta 4) ----------

    [Fact]
    public void Istatistik_Temel()
    {
        int[] dizi = { 42, 7, 88, 15, 63 };
        Assert.Equal(43.0, Istatistik.Ortalama(dizi));
        Assert.Equal(88, Istatistik.EnBuyuk(dizi));
        Assert.Equal(7, Istatistik.EnKucuk(dizi));
        Assert.Equal(42.0, Istatistik.Medyan(dizi));
        Assert.Equal(new[] { 42, 7, 88, 15, 63 }, dizi); // Medyan orijinal diziyi bozmaz
        Assert.Equal(25.0, Istatistik.Medyan(new[] { 30, 10, 20, 40 }) - 0.0);
        Assert.Equal(0, Istatistik.Ortalama(Array.Empty<int>()));
    }

    [Fact]
    public void Istatistik_Gruplama_Params()
    {
        int[] yaslar = { 0, 17, 18, 29, 30, 44, 45, 64, 65, 99 };
        int[] gruplar = Istatistik.GruplaraAyir(yaslar, 0, 18, 30, 45, 65);
        Assert.Equal(new[] { 2, 2, 2, 2, 2 }, gruplar);
        Assert.Equal(new[] { "0–17", "18–29", "30–44", "45–64", "65+" }, Istatistik.GrupEtiketleri(0, 18, 30, 45, 65));
    }

    [Fact]
    public void IstatistikHesapla_YalnizYasayanlar()
    {
        var m = new NufusMudurlugu();
        var genc = Ornek.Vatandas("Ali", "Kaya", Cinsiyet.Erkek, DateTime.Today.AddYears(-20));
        var yasli = Ornek.Vatandas("Ayşe", "Kaya", Cinsiyet.Kadin, DateTime.Today.AddYears(-70));
        var olu = Ornek.Vatandas("Hasan", "Kaya", Cinsiyet.Erkek, new DateTime(1930, 1, 1));
        olu.OlumTarihi = new DateTime(2000, 1, 1);
        m.VatandasEkle(genc); m.VatandasEkle(yasli); m.VatandasEkle(olu);

        IstatistikRaporu r = m.IstatistikHesapla();

        Assert.Equal(2, r.ToplamNufus);
        Assert.Equal(1, r.Erkek);
        Assert.Equal(1, r.Kadin);
        Assert.Equal(1, r.VefatEden);
        Assert.Equal(45.0, r.OrtalamaYas);
        Assert.Same(yasli, r.EnYasli);
        Assert.Same(genc, r.EnGenc);
        Assert.Equal(2, r.IlDagilimi["Elazığ"]);
        Assert.Equal(1, r.YasGrubuDagilimi["18–29"]);
        Assert.Equal(1, r.YasGrubuDagilimi["65+"]);
        Assert.Equal(2, r.MedeniHalDagilimi[MedeniHal.Bekar]);
    }

    // ---------- Belgeler (Hafta 9 + Hafta 8 biçimlendirme) ----------

    [Fact]
    public void Belge_NufusKayitOrnegi_UyariVeBilgilerIcerir()
    {
        NufusMudurlugu m = new SahteVeriUretici(5).Uret(10);
        Vatandas v = m.Vatandaslar.First(x => m.Anne(x) != null);
        Belge belge = new NufusKayitOrnegi(v, m);
        string metin = belge.MetinOlarakAl();
        Assert.Contains(Sabitler.BelgeUyarisi, metin);
        Assert.Contains(v.Tc.Deger, metin);
        Assert.Contains(v.Soyad, metin);
        Assert.Contains(m.Anne(v)!.Ad, metin);
        Assert.Contains("NÜFUS KAYIT ÖRNEĞİ", belge.Baslik);
    }

    [Fact]
    public void Belge_AileKayitOrnegi_CocuklariListeler()
    {
        NufusMudurlugu m = new SahteVeriUretici(5).Uret(10);
        Vatandas ebeveyn = m.Vatandaslar.First(x => m.Cocuklar(x).Count >= 2);
        IYazdirilabilir belge = new AileKayitOrnegi(ebeveyn, m);   // arayüz üzerinden kullanım
        string metin = belge.MetinOlarakAl();
        foreach (Vatandas c in m.Cocuklar(ebeveyn))
            Assert.Contains(c.Tc.Deger, metin);
        Assert.Contains(Sabitler.BelgeUyarisi, metin);
    }
}
