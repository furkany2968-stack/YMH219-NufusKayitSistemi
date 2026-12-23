# Nüfus Kayıt Sistemi (Demo) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Sahte verilerle gerçekten çalışan, YMH219 Nesne Tabanlı Programlama föylerinin (Hafta 1–12) tüm konularını kullanan bir nüfus müdürlüğü masaüstü uygulaması.

**Architecture:** İki projeli çözüm. `NufusKutuphanesi` (Class Library, .dll) tüm iş kurallarını, modelleri, işlemleri, dosya kalıcılığını ve sahte veri üretimini içerir; arayüzden bağımsızdır ve xUnit ile test edilir. `NufusKayitUygulamasi` (Windows Forms + DevExpress) yalnızca arayüzdür, kütüphaneyi proje başvurusuyla kullanır. Veri `Veri/` klasöründe `;` ayraçlı CSV dosyalarında (StreamWriter/StreamReader) tutulur.

**Tech Stack:** C#, .NET 10 (`net10.0`, `net10.0-windows`), Windows Forms, DevExpress 26.2.3 (Grid, Navigation/Ribbon, Charts, Reporting, Design), xUnit.

**Spec:** Sohbette onaylanan plan + föyler (`Hafta1..12_Ogrenci_Foyu`, `YMH219_Ek_Uygulama_Odevleri_Ogrenci_Foyu`). Föy → kod eşlemesi `README.md` içinde tablo olarak yer alır.

## Global Constraints

- Uygulama adı: `Nüfus Kayıt Sistemi (Demo)`. Gerçek kurum adı/logosu kullanılmaz; her belgede "DEMO — resmi geçerliliği yoktur" ibaresi bulunur.
- Tüm veriler sahtedir; TC numaraları algoritmaya uygun üretilir.
- Hedef çatı: `net10.0` (kütüphane, test), `net10.0-windows` (WinForms). DevExpress sürümü sabit `26.2.3`.
- DevExpress paketleri yerel klasörden: `C:\Program Files\DevExpress 26.2\Components\System\Components\packages` (`nuget.config` ile).
- Türkçe büyük/küçük harf dönüşümleri her zaman `CultureInfo("tr-TR")` ile yapılır (Hafta 8 uyarısı).
- CSV ayracı `;`, tarih biçimi `yyyy-MM-dd`, kodlama UTF-8. Kullanıcı metnindeki `;` ve satır sonları `,`/boşluk ile değiştirilir.
- Kod, föylerdeki adlandırma stiline uyar (Türkçe, ASCII sınıf/metot adları: `Vatandas`, `YasHesapla`).
- Reşit yaşı `18` (`Vatandas.ResitYasi`, static readonly).
- Demo personel: `memur` / `Memur2026!` (Memur), `mudur` / `Mudur2026!` (Müdür). Şifreler SHA-256 özetiyle saklanır.

## Review Focus

1. **Bozuk/elle düzenlenmiş CSV satırı** → uygulama çökmez; satır atlanır, `sistem.log`'a uyarı yazılır. Test: `Yukle_BozukSatiriAtlar` (Task 5).
2. **Kaydetme sırasında yarıda kalma** → önce `.tmp` dosyasına yazılır, sonra `File.Move(..., overwrite:true)`; eski dosya bozulmaz. Test: `Kaydet_SonraYukle_AyniVeri` (Task 5).
3. **Ölü kişi üzerinde işlem** (evlilik, adres, ikinci ölüm, ebeveyn olarak doğum) → `GecersizIslemHatasi`. Testler Task 4'te.
4. **Yakın akraba evliliği / kendisiyle evlilik / aynı cinsiyet / 18 yaş altı** → `GecersizIslemHatasi`. Testler Task 4'te.
5. **Kullanıcı metninde `;` veya Türkçe İ/ı** → CSV bozulmaz, ad doğru büyütülür (`ışık` → `IŞIK`, `i̇` değil `İ`). Test: `Soyad_TurkceBuyukHarf`, `AdresDetay_NoktaliVirgulTemizlenir` (Task 2).

---

## Dosya Yapısı

```
NufusKayitSistemi.sln
nuget.config                       DevExpress yerel kaynağı + nuget.org
.gitignore                         bin/ obj/ .vs/ Veri/
README.md                          amaç, kurulum, föy eşlemesi, ekran görüntüleri
src/NufusKutuphanesi/
  Sabitler.cs                      (H5) const SistemAdi, BelgeUyarisi
  Modeller/Enumlar.cs              (H6) Cinsiyet, MedeniHal, KanGrubu, IslemTuru, Yetki
  Modeller/TcKimlik.cs             (H6,H8) readonly struct, ==, !=, algoritma, Regex
  Modeller/Kisi.cs                 (H9) abstract temel sınıf
  Modeller/Vatandas.cs             (H1,H2,H5) property doğrulama, ctor overload, static sayaç
  Modeller/Personel.cs             (H9) Kisi'den türer, şifre özeti
  Modeller/Adres.cs                (H2) doğrulamalı adres
  Modeller/Hane.cs                 (H5) "Ev" karşılığı: OrtalamaYas, EnYasli
  Modeller/Arayuzler.cs            (H9) IAnahtarli, IDogrulanabilir, IYazdirilabilir
  Hatalar/Hatalar.cs               (H10) NufusHatasi ve türevleri
  Veri/Depo.cs                     (H10) Depo<T> where T : class, IAnahtarli + olaylar
  Veri/CsvVeriDeposu.cs            (H11) Kaydet/Yukle, .tmp ile güvenli yazma
  Veri/SahteVeriUretici.cs         (H4) Random + diziler
  Veri/SahteVeriKaynaklari.cs      (H4) ad, soyad, il/ilçe, meslek dizileri
  Gunluk/Kayit.cs                  (H7) sistem günlüğü satırı (alias çakışması örneği)
  Gunluk/Gunlukcu.cs               (H11) sistem.log yazma/okuma, #if HATA_AYIKLAMA
  Islemler/Kayit.cs                (H7) yapılan işlemin kaydı (aynı ad, farklı namespace)
  Islemler/Islem.cs                (H9) abstract Islem
  Islemler/DogumIslemi.cs ... OlumIslemi.cs, EvlilikIslemi.cs, BosanmaIslemi.cs, AdresDegisikligiIslemi.cs
  Yardimcilar/MetinYardimcisi.cs   (H8) Türkçe büyük harf, Regex, temizleme
  Yardimcilar/Istatistik.cs        (H4) static dizi metotları, params, Array.Sort
  Belgeler/Belge.cs                (H9) abstract Belge : IYazdirilabilir
  Belgeler/NufusKayitOrnegi.cs, AileKayitOrnegi.cs   (H8 hizalı biçimlendirme)
  NufusMudurlugu.cs                (H3,H6,H10) composition, indexer, overload, event
  IstatistikRaporu.cs              özet veri sınıfı
src/NufusKayitUygulamasi/  (WinForms, DevExpress; proje adı sınıf adı NufusMudurlugu ile çakışmasın diye farklı)
  Program.cs                       (H1,H11) giriş noktası, #if HATA_AYIKLAMA
  Formlar/GirisFormu(.Designer).cs (H12) PasswordChar, AcceptButton
  Formlar/AnaForm(.Designer).cs    RibbonForm + GridControl
  Formlar/VatandasKartiFormu(.Designer).cs
  Formlar/VatandasFormu(.Designer).cs   yeni kayıt / düzenleme
  Formlar/DogumFormu, EvlilikFormu, OlumFormu, AdresFormu (.Designer).cs
  Formlar/IstatistikFormu(.Designer).cs ChartControl
  Formlar/IslemGunluguFormu(.Designer).cs
  Kontroller/TcSecici(.Designer).cs     yeniden kullanılabilir TC arama kontrolü
  Raporlar/BelgeRaporu.cs          XtraReport (önizleme, PDF, yazdır)
  Yardimcilar/Mesaj.cs             XtraMessageBox sarmalayıcı, hata gösterimi
tests/NufusKutuphanesi.Tests/      xUnit
```

---

### Task 1: Çözüm iskeleti

**Files:** `NufusKayitSistemi.sln`, `nuget.config`, `.gitignore`, üç `.csproj`.

- [ ] `dotnet new sln --format sln`, `classlib` (net10.0), `winforms` (net10.0-windows), `xunit` (net10.0); proje başvuruları: WinForms→Kütüphane, Test→Kütüphane.
- [ ] `nuget.config`: `<clear/>`, `nuget.org`, `DevExpress Local` = yerel klasör.
- [ ] WinForms projesine `DevExpress.Win.Grid`, `.Navigation`, `.Charts`, `.Reporting`, `.Design` `26.2.3`.
- [ ] Kütüphane `.csproj`: `<Nullable>enable</Nullable>`, `<DefineConstants>$(DefineConstants);HATA_AYIKLAMA</DefineConstants>` yalnız Debug'da.
- [ ] Doğrulama: `dotnet build` → 0 hata.

### Task 2: Modeller, TcKimlik, hatalar, metin yardımcısı

**Interfaces — Produces:**
- `enum Cinsiyet { Erkek, Kadin }`, `enum MedeniHal { Bekar, Evli, Bosanmis, Dul }`, `enum KanGrubu { Bilinmiyor, ARhPozitif, ARhNegatif, BRhPozitif, BRhNegatif, ABRhPozitif, ABRhNegatif, SifirRhPozitif, SifirRhNegatif }`, `enum IslemTuru { YeniKayit, KayitDuzeltme, KayitSilme, Dogum, Evlilik, Bosanma, Olum, AdresDegisikligi }`, `enum Yetki { Memur, Mudur }`.
- `readonly struct TcKimlik : IEquatable<TcKimlik>`: `TcKimlik(string deger)` (geçersizse `GecersizTcKimlikHatasi`), `string Deger`, `static bool GecerliMi(string? deger)`, `static TcKimlik Uret(Random rnd)`, `static bool TryParse(string?, out TcKimlik)`, `operator ==`, `operator !=`, `Equals`, `GetHashCode`, `ToString()`.
- Algoritma: 11 hane, ilk hane ≠ 0; `h10 = ((h1+h3+h5+h7+h9)*7 - (h2+h4+h6+h8)) mod 10` (negatifse +10); `h11 = (h1+…+h10) mod 10`. Regex ön kontrol `^[1-9][0-9]{10}$`.
- Hatalar: `NufusHatasi : Exception`; `GecersizTcKimlikHatasi`, `GecersizVeriHatasi`, `VatandasBulunamadiHatasi(string tc)`, `GecersizIslemHatasi`, `KayitZatenVarHatasi(string anahtar)`, `KayitBulunamadiHatasi(string anahtar)` — hepsi `: NufusHatasi`, `base(mesaj)` ile.
- `MetinYardimcisi` (static): `string BuyukHarf(string)`, `string IlkHarfBuyuk(string)` (her kelime), `string CsvTemizle(string?)` (`;`→`,`, `\r\n`→` `, Trim), `bool AdGecerliMi(string)` Regex `^[A-Za-zÇĞİÖŞÜçğıöşü]+( [A-Za-zÇĞİÖŞÜçğıöşü]+)*$` ve uzunluk 2–40, `bool TelefonGecerliMi(string)` `^05[0-9]{9}$`, `bool EpostaGecerliMi(string)` `^[\w\.-]+@[\w\.-]+\.\w+$` (föydeki kalıp).
- `Adres`: `Il`, `Ilce`, `Mahalle`, `Detay` (boş olamaz → `GecersizVeriHatasi`; `CsvTemizle` uygulanır; Il/Ilce/Mahalle `IlkHarfBuyuk`), `string Anahtar` (hane eşleştirmesi için normalize metin), `ToString()`.
- `abstract class Kisi`: `Ad` (doğrulamalı, `IlkHarfBuyuk`), `Soyad` (doğrulamalı, `BuyukHarf`), `string TamAd()`, `abstract string Tanim()`, `static int OlusturulanNesneSayisi` (her ctor'da ++).
- `class Vatandas : Kisi, IAnahtarli, IDogrulanabilir`: `static readonly int ResitYasi = 18`; `TcKimlik Tc { get; }` (yalnız ctor); `Cinsiyet`, `DateTime DogumTarihi` (1900-01-01 ≤ x ≤ bugün, aksi `GecersizVeriHatasi`), `DogumYeri` (boş → "Belirtilmedi"), `Meslek` (boş → "Belirtilmedi"), `KanGrubu`, `MedeniHal`, `string? AnneTc`, `BabaTc`, `EsTc`, `string? KizlikSoyadi`, `Adres Adres`, `DateTime? OlumTarihi`, `string? Telefon` (doğrulamalı, boş → null), `string? Eposta` (doğrulamalı, boş → null), `bool YasiyorMu`, `int YasHesapla(DateTime? referans = null)` (doğum günü hesaba katılır, ölmüşse ölüm tarihindeki yaş), `string BilgiYaz()`, `string Anahtar => Tc.Deger`, `List<string> Dogrula()` (tutarlılık hataları listesi).
  - Ctor overload: `Vatandas(TcKimlik tc, string ad, string soyad, Cinsiyet cinsiyet, DateTime dogumTarihi)` ve `Vatandas(TcKimlik tc, string ad, string soyad, Cinsiyet cinsiyet, DateTime dogumTarihi, string dogumYeri, Adres adres) : this(...)`.
- `Personel : Kisi, IAnahtarli`: `KullaniciAdi`, `Yetki`, `string SifreOzeti`, `Personel(string kullaniciAdi, string ad, string soyad, Yetki yetki, string sifreOzeti)`, `static string Ozetle(string sifre)` (SHA-256 hex), `bool SifreDogruMu(string sifre)`.
- `Hane`: `Hane(Adres adres)`, `UyeEkle(Vatandas)`, `IReadOnlyList<Vatandas> Uyeler`, `double OrtalamaYas()` (boşsa 0), `Vatandas? EnYasli()`.
- Arayüzler: `IAnahtarli { string Anahtar { get; } }`, `IDogrulanabilir { List<string> Dogrula(); }`, `IYazdirilabilir { string Baslik { get; } string MetinOlarakAl(); }`.

**Tests (`TcKimlikTestleri`, `VatandasTestleri`, `MetinYardimcisiTestleri`):**
- `GecerliMi_BilinenGecerliNumara` — `10000000146` → true.
- `GecerliMi_Gecersizler` — `null`, `""`, `"01234567890"`, `"1000000014"`, `"10000000147"`, `"1000000014a"` → false.
- `Uret_HerZamanGecerli` — 1000 üretim, hepsi `GecerliMi`.
- `Esitlik_Operatorleri` — aynı değer `==` true, farklı `!=` true.
- `Ctor_Gecersiz_Firlatir` — `new TcKimlik("123")` → `GecersizTcKimlikHatasi`.
- `Soyad_TurkceBuyukHarf` — `"ışık"` → `"IŞIK"`, `"yiğit"` → `"YİĞİT"`.
- `Ad_Gecersiz_Firlatir` — `"A"`, `"Ali3"`, `""` → `GecersizVeriHatasi`.
- `DogumTarihi_Gelecek_Firlatir`.
- `Meslek_Bos_Belirtilmedi`.
- `YasHesapla_DogumGunuOncesi` — doğum 2000-06-15, referans 2026-06-14 → 25; 2026-06-15 → 26.
- `Telefon_Gecersiz_Firlatir`, `Eposta_FoydekiKalip`.
- `AdresDetay_NoktaliVirgulTemizlenir` — `"No: 5; Daire 2"` → `"No: 5, Daire 2"`.
- `Hane_OrtalamaVeEnYasli`, `Hane_Bos_Ortalama0`.
- `Personel_SifreDogrulama`.

### Task 3: Depo<T>

**Produces:** `delegate void DepoOlayHandler<T>(T eleman)`; `class Depo<T> where T : class, IAnahtarli`: `event DepoOlayHandler<T>? ElemanEklendi`, `ElemanSilindi`; `int Sayi`; `void Ekle(T)` (aynı anahtar → `KayitZatenVarHatasi`); `T Getir(string anahtar)` (yoksa `KayitBulunamadiHatasi`); `bool TryGetir(string, out T?)`; `bool VarMi(string)`; `void Sil(string anahtar)`; `IReadOnlyList<T> Tumu()` (ekleme sırası); `void Temizle()`. İçte `Dictionary<string,T>` + `List<T>`.

**Tests (`DepoTestleri`):** `Ekle_OlayTetiklenir_IkiDinleyici` (çoklu temsilci, H10 görevi), `Ekle_Ayni_Firlatir`, `Getir_Yok_Firlatir`, `Sil_OlayVeSayi`, `Tumu_EklemeSirasi`.

### Task 4: İşlemler ve NufusMudurlugu

**Produces:**
- `Islemler.Kayit`: `Kayit(DateTime tarih, IslemTuru tur, string tc, string aciklama, string personel)`, aynı adlı özellikler.
- `abstract class Islem`: `abstract IslemTuru Tur { get; }`, `DateTime Tarih { get; }` (ctor'da verilir, varsayılan `DateTime.Now`), `abstract string IlgiliTc { get; }`, `protected internal abstract void Dogrula(NufusMudurlugu m)` (kural ihlalinde `GecersizIslemHatasi`), `protected internal abstract void Uygula(NufusMudurlugu m)`, `public abstract string Aciklama()`.
- `DogumIslemi(string ad, Cinsiyet cinsiyet, DateTime dogumTarihi, string dogumYeri, string anneTc, string? babaTc)`; `Vatandas? OlusanVatandas { get; }`. Kurallar: anne var, kadın, doğum tarihinde yaşıyor ve ≥15 yaşında; baba verilmişse var, erkek, ≥15 yaşında (doğumdan önce ölmüş olabilir); tarih ≤ bugün. Soyad: babanın soyadı, yoksa annenin. Adres: annenin adresi. Medeni hal Bekar. Yeni benzersiz TC.
- `EvlilikIslemi(string tc1, string tc2, DateTime tarih)`. Kurallar: ikisi de var ve yaşıyor, farklı kişi, farklı cinsiyet, ikisi de ≥18, ikisi de Evli değil, yakın akraba değil (ebeveyn–çocuk, aynı anne veya aynı baba). Uygula: `EsTc` karşılıklı, `MedeniHal = Evli`, kadının `KizlikSoyadi = eski Soyad`, `Soyad = kocanın soyadı`.
- `BosanmaIslemi(string tc, DateTime tarih)`. Kural: Evli ve eşi kayıtlı. Uygula: ikisi `Bosanmis`, `EsTc = null`, kadının soyadı `KizlikSoyadi`'na döner ve `KizlikSoyadi = null`.
- `OlumIslemi(string tc, DateTime olumTarihi)`. Kural: yaşıyor, doğumdan önce değil, gelecekte değil. Uygula: `OlumTarihi`; evliyse eş `Dul`, eşin `EsTc = null` (ölen kişinin `EsTc`'si kalır).
- `AdresDegisikligiIslemi(string tc, Adres yeniAdres)`. Kural: yaşıyor, yeni adres eskisiyle aynı değil.
- `NufusMudurlugu`:
  - `NufusMudurlugu()`; `Depo<Vatandas> Vatandaslar`, `Depo<Personel> Personeller`, `IReadOnlyList<Islemler.Kayit> IslemKayitlari`.
  - Indexer `Vatandas this[string tc]` ve `this[TcKimlik tc]` (yoksa `VatandasBulunamadiHatasi`); `Vatandas? Bul(string? tc)`.
  - Overload: `void VatandasEkle(Vatandas v, Personel? yapan = null)`; `Vatandas VatandasEkle(string ad, string soyad, Cinsiyet c, DateTime dogum, Adres adres, Personel? yapan = null)` (TC üretir).
  - Overload: `List<Vatandas> Ara(string metin)` (TC başlangıcı veya ad/soyad içerir, tr-TR büyük harf karşılaştırma); `List<Vatandas> Ara(string ad, string soyad)`.
  - Aile: `Vatandas? Anne(Vatandas)`, `Baba`, `Es`, `List<Vatandas> Cocuklar(Vatandas)`, `List<Vatandas> Kardesler(Vatandas)`, `bool YakinAkrabaMi(Vatandas a, Vatandas b)`, `Hane HaneGetir(Vatandas)` (aynı `Adres.Anahtar`, yaşayanlar).
  - `Islemler.Kayit IslemYap(Islem islem, Personel yapan)`: Dogrula → Uygula → kayıt ekle → `IslemYapildi` olayı.
  - `void Guncelle(Vatandas v, Personel yapan)` (KayitDuzeltme kaydı), `void Sil(string tc, Personel yapan)` (yalnız `Yetki.Mudur`, aksi `GecersizIslemHatasi`; başkasının anne/baba/eş referansı varsa silinmez).
  - `TcKimlik YeniTcUret()` (benzersiz). `Random` alanı ctor'da tohumlanabilir: `NufusMudurlugu(int? tohum = null)`.
  - Olaylar: `delegate void VatandasEklendiHandler(Vatandas v)`, `delegate void IslemYapildiHandler(Islemler.Kayit k)`; `event VatandasEklendi`, `event IslemYapildi`.
  - `Personel? GirisYap(string kullaniciAdi, string sifre)`.
  - `IstatistikRaporu IstatistikHesapla()`.
  - `void IslemKaydiEkle(Islemler.Kayit k)` (yükleme için, internal).

**Tests (`IslemTestleri`, `NufusMudurluguTestleri`):** her kural için bir test; örnekler:
- `Dogum_SoyadBabadanAdresAnneden`, `Dogum_AnneErkek_Hata`, `Dogum_AnneOlu_Hata`, `Dogum_Gelecek_Hata`.
- `Evlilik_Basarili_SoyadDegisir`, `Evlilik_ResitDegil_Hata`, `Evlilik_AyniCinsiyet_Hata`, `Evlilik_Kardes_Hata`, `Evlilik_ZatenEvli_Hata`, `Evlilik_Kendisi_Hata`, `Evlilik_Olu_Hata`.
- `Bosanma_SoyadGeriDoner`, `Bosanma_Bekar_Hata`.
- `Olum_EsDulOlur`, `Olum_IkinciKez_Hata`, `Olum_DogumdanOnce_Hata`.
- `Adres_Olu_Hata`, `Adres_HaneDegisir`.
- `Indexer_Yok_Firlatir`, `Ara_TurkceBuyukKucukHarfDuyarsiz` (`"ışık"` ↔ `"IŞIK"`).
- `IslemYap_OlayTetiklenir_KayitEklenir`, `Sil_MemurYetkisiz_Hata`, `Sil_ReferansVar_Hata`.

### Task 5: Kalıcılık, günlük, sahte veri, istatistik, belgeler

**Produces:**
- `CsvVeriDeposu(string klasor)`: `string Klasor`, `bool VeriVarMi()`, `void Kaydet(NufusMudurlugu m)`, `NufusMudurlugu Yukle(Gunlukcu? gunluk = null)`. Dosyalar `vatandaslar.csv`, `personel.csv`, `islemler.csv` (başlık satırlı). Yazma: `Directory.CreateDirectory`, `StreamWriter(tmp)` → `File.Move(tmp, hedef, true)`. Okuma: `StreamReader`, `Split(';')`; hatalı satır atlanır ve günlüğe yazılır.
- `Gunluk.Kayit(DateTime Tarih, string Seviye, string Mesaj)`, `string SatirOlustur()`, `static bool TryAyristir(string, out Kayit?)`.
- `Gunlukcu(string klasor)`: `Bilgi(string)`, `Uyari(string)`, `Hata(string)` → `sistem.log`'a append (`StreamWriter(dosya, true)`); `List<Gunluk.Kayit> Oku()`; `#if HATA_AYIKLAMA` ile `Debug.WriteLine`.
- `SahteVeriUretici(int tohum)`: `NufusMudurlugu Uret(int aileSayisi = 150)` → ~500 kişi: büyükanne/büyükbaba kuşağı (bazıları ölü), evli çiftler (kadın kocanın soyadını alır, `KizlikSoyadi` dolu), çocuklar (anne en az 18 yaşındayken), bekâr yetişkinler, boşanmış ve dul örnekleri; her aile bir il/ilçe/mahallede; iki demo personel.
- `Istatistik` (static): `double Ortalama(int[])`, `int EnBuyuk(int[])`, `int EnKucuk(int[])`, `double Medyan(int[])` (kopya + `Array.Sort`), `int[] GruplaraAyir(int[] degerler, params int[] sinirlar)` (sınırlar `[0,18,30,45,65]` → 5 grup: 0–17, 18–29, 30–44, 45–64, 65+).
- `IstatistikRaporu`: `ToplamNufus`, `Erkek`, `Kadin`, `OrtalamaYas`, `MedyanYas`, `Vatandas? EnYasli`, `EnGenc`, `Dictionary<string,int> IlDagilimi`, `Dictionary<string,int> YasGrubuDagilimi`, `Dictionary<MedeniHal,int> MedeniHalDagilimi`, `int VefatEden`. Yalnız yaşayanlar sayılır (VefatEden hariç).
- `abstract Belge : IYazdirilabilir`: `string BelgeNo`, `DateTime DuzenlenmeTarihi`, `abstract string Baslik`, `protected abstract string GovdeOlustur()`, `string MetinOlarakAl()` (başlık + govde + `Sabitler.BelgeUyarisi`). `NufusKayitOrnegi(Vatandas v, NufusMudurlugu m)`, `AileKayitOrnegi(Vatandas v, NufusMudurlugu m)`; alanlar `{etiket,-22}: {deger}` hizasıyla.

**Tests:** `Kaydet_SonraYukle_AyniVeri` (geçici klasör; kişi sayısı, ilişkiler, ölüm tarihi, kızlık soyadı, işlem kayıtları korunur), `Yukle_BozukSatiriAtlar`, `SahteVeri_TumTcGecerliVeBenzersiz`, `SahteVeri_IliskilerTutarli` (eşler karşılıklı, anne kadın, baba erkek, çocuk ebeveynden genç, her `Dogrula()` boş), `SahteVeri_AyniTohumAyniSonuc`, `Istatistik_Temel`, `Istatistik_Gruplama`, `Belge_UyariIcerir`, `Gunluk_YazOku`.

### Task 6: DevExpress arayüzü

Her form `XtraForm` (ana form `RibbonForm`), kontroller `.Designer.cs` içinde `InitializeComponent` ile tanımlanır (VS Tasarımcı'da açılabilir). Hatalar `Mesaj.Hata(Exception)` ile `XtraMessageBox`'ta gösterilir; `NufusHatasi` dışındaki hatalar ayrıca günlüğe yazılır.

- `Program.Main`: veri klasörü `Path.Combine(AppContext.BaseDirectory, "Veri")`; veri yoksa `SahteVeriUretici(2026).Uret()` + `Kaydet`; `GirisFormu` → OK ise `AnaForm`.
- `GirisFormu`: `txtKullanici`, `txtSifre` (`UseSystemPasswordChar`), `btnGiris` (AcceptButton), `btnCikis`; 3 hatalı denemede kapanır; demo bilgisi etikette.
- `AnaForm`: Ribbon sayfaları **Vatandaş** (Yeni Kayıt, Kartı Aç, Sil), **İşlemler** (Doğum, Evlilik, Boşanma, Ölüm, Adres), **Raporlar** (İstatistik, İşlem Günlüğü), **Sistem** (Veriyi Sıfırla, Çıkış). `GridControl` (TC, Ad, Soyad, Cinsiyet, Doğum, Yaş, Medeni Hal, İl, İlçe, Durum), find panel açık, çift tık → kart. Durum çubuğu: nüfus, oturum açan personel. `IslemYapildi`/`VatandasEklendi` olayıyla liste ve durum yenilenir; her işlemden sonra `Kaydet`. Kapanışta `DialogResult` onayı.
- `VatandasKartiFormu`: sekmeler Kimlik / Adres / Aile (yakınlık listesi, çift tık o kişinin kartı) / Hane / İşlem Geçmişi; düğmeler Nüfus Kayıt Örneği, Aile Kayıt Örneği, Düzenle.
- `VatandasFormu`: yeni kayıt ve düzenleme (düzenlemede TC, doğum tarihi salt-okunur).
- `TcSecici` (UserControl): TC TextEdit + Bul düğmesi + ad etiketi; `Vatandas? Secili`, `event EventHandler? SecimDegisti`.
- İşlem formları: `DogumFormu`, `EvlilikFormu`, `OlumFormu`, `AdresFormu`; Boşanma `TcSecici` içeren küçük onay formu yerine `XtraInputBox` + onay.
- `IstatistikFormu`: özet etiketleri + 3 `ChartControl` (cinsiyet pasta, yaş grubu sütun, il sütun).
- `IslemGunluguFormu`: işlem kayıtları grid + sistem günlüğü sekmesi.
- `BelgeRaporu : XtraReport`: tek `XRLabel`, Consolas, belge metni; `ReportPrintTool.ShowPreviewDialog()` (PDF/yazdır önizlemeden).
- Doğrulama: `dotnet build` 0 hata; uygulama açılır, giriş yapılır, her işlem bir kez ekranda denenir.

### Task 7: README, .gitignore, inceleme

- README: amaç, teknolojiler, kurulum (DevExpress 26.2 + .NET 10), çalıştırma, demo giriş bilgileri, föy→kod tablosu, 2 ekran görüntüsü (`docs/ekran/`), bilinen sınırlamalar, öğrenci adı/no yer tutucu.
- `dotnet test` tümü geçer; `comprehensive-review` ile inceleme, bulgular düzeltilir.
