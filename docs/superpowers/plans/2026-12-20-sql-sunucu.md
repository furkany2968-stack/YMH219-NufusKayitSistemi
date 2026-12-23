# SQL Server'a Geçiş — Uygulama Planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Nüfus Kayıt Sistemi verilerini CSV dosyaları yerine SQL Server Express'te, ilişkili tablolarda ve her işlemi tek transaction'la kaydederek tutmak.

**Architecture:** Kütüphaneye `IVeriDeposu` arayüzü ve onu uygulayan `SqlVeriDeposu` (ADO.NET, parametreli komutlar) eklenir; CSV deposu aynı arayüzü uygular ve dışa/içe aktarma için kalır. SQL deposu son yükleme/kaydın satır özetini tutar ve `Kaydet`'te yalnızca farkı tek transaction'da yazar. Uygulama açılışta `ayarlar.json`'daki sunucuya bağlanır; bağlanamazsa Sunucu Ayarları penceresini açar.

**Tech Stack:** .NET 10, C#, `Microsoft.Data.SqlClient`, SQL Server Express (`.\SQLEXPRESS`), xUnit, DevExpress 26.2 WinForms.

**Spec:** `docs/superpowers/specs/2026-12-20-sql-sunucu-design.md`

## Global Constraints

- Sunucu varsayılanı `.\SQLEXPRESS`, veritabanı `NufusKayitDemo`, Windows kimlik doğrulaması (`IntegratedSecurity=true`, `TrustServerCertificate=true`).
- Tablolar: `Vatandaslar`, `Personeller`, `IslemKayitlari`; `AnneTc`/`BabaTc`/`EsTc` → `Vatandaslar(Tc)` FK; `IslemKayitlari.Personel` → `Personeller(KullaniciAdi)` FK; `IslemKayitlari.Tc` FK değil.
- Metin `nvarchar`, veritabanı karşılaştırması `Turkish_CI_AS`; enum'lar metin olarak saklanır.
- Her değer `SqlParameter` ile gider; SQL metnine kullanıcı verisi birleştirilmez.
- Her `Kaydet` tek transaction; hata olursa geri alınır ve özet güncellenmez.
- Kütüphanenin iş kuralları (NufusMudurlugu, Islemler, Modeller) veritabanına bağımlı olmaz.
- `CsvVeriDeposu`'nun public imzaları korunur; mevcut 111 test değiştirilmeden geçer.
- Testler ve otomatik kontrol kendi geçici veritabanlarında (`NufusTest_<guid>`, `NufusKontrol_<guid>`) çalışır ve bitince siler. Test sunucusu: `NUFUS_TEST_SUNUCU` ortam değişkeni, yoksa `.\SQLEXPRESS`.
- Kimlik/kurum adı yok; "Nüfus Kayıt Sistemi (Demo)".
- Git deposu yok: commit adımları yok (önceki planın Ruling'i).

## Review Focus

1. **Sunucu oturum ortasında düşerse** → kayıt hatası gösterilir, bellekteki işlem durur, sunucu geri gelince sonraki `Kaydet` kaçan farkı da yazar. Test: `Kaydet_BasarisizOlunca_SonrakiKayitFarkiYazar` (Task 2).
2. **Adda/adreste `'`, `;`, `--`, Türkçe İ/ı/ş/ğ** → veritabanına aynen yazılıp okunur, SQL bozulmaz. Test: `Kaydet_OzelKarakterler_AynenSaklanir` (Task 2).
3. **Aynı kayıtta birbirine eş iki yeni kişi / eşi olan kişinin silinmesi** → FK sırası yüzünden hata olmaz. Test: `Kaydet_YeniEvliCift_IliskilerYazilir`, `Kaydet_SilinenKisi_Silinir` (Task 2).
4. **Veriyi Sıfırla (yeni müdürlük nesnesi)** → eski satırlar kalmadan tam değiştirme, tek transaction. Test: `Kaydet_YeniMudurluk_TumVeriyiDegistirir` (Task 2).
5. **Eski CSV'de var olmayan kişiyi gösteren anne/baba/eş** → içe aktarma durmaz, bağlantı boşaltılır, uyarı yazılır. Test: `CsvdenAktar_KopukIliskiBosaltilir` (Task 3).

---

### Task 1: Arayüz, ortak dönüştürücü, SQL paketi ve test veritabanı

**Files:**
- Create: `src/NufusKutuphanesi/Veri/IVeriDeposu.cs`, `src/NufusKutuphanesi/Veri/KayitDonusturucu.cs`
- Modify: `src/NufusKutuphanesi/Veri/CsvVeriDeposu.cs`, `src/NufusKutuphanesi/NufusKutuphanesi.csproj`, `src/NufusKutuphanesi/Hatalar/Hatalar.cs`
- Test: `tests/NufusKutuphanesi.Tests/SqlTestVeritabani.cs`, `tests/NufusKutuphanesi.Tests/SqlDepoTestleri.cs`

**Interfaces:**
- Produces: `public interface IVeriDeposu { bool VeriVarMi(); NufusMudurlugu Yukle(Gunlukcu? gunluk = null); void Kaydet(NufusMudurlugu m); }`
- Produces: `internal static class KayitDonusturucu { string[] VatandasAlanlari(Vatandas v); Vatandas VatandasOlustur(string[] a); T EnumAl<T>(string metin); }` (CSV'deki mevcut kod buraya taşınır, alan sırası `vatandasBasliklari` ile aynı).
- Produces: `public class VeritabaniHatasi : NufusHatasi` (kullanıcıya gösterilecek bağlantı/şema mesajı).
- Produces (test): `sealed class SqlTestVeritabani : IDisposable { string Sunucu; string Ad; }` — ctor `NufusTest_<guid>` adı üretir; Dispose `SqlConnection.ClearAllPools()` sonrası `ALTER DATABASE … SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE` (varsa).

- [ ] **Step 1:** SQL Server'a erişimi kontrol et: `sqlcmd`/PowerShell ile `.\SQLEXPRESS`'e bağlan. Expected: bağlantı açılır. Açılmazsa DUR ve kullanıcıdan SQL Server Express kurulumunu iste (dış bağımlılık).
- [ ] **Step 2:** `Microsoft.Data.SqlClient` paketini kütüphaneye ekle; `dotnet build`. Expected: 0 hata.
- [ ] **Step 3: Failing test** `Sunucu_Erisilebilir`: `using var db = new SqlTestVeritabani(); new SqlVeriDeposu(db.Sunucu, db.Ad).BaglantiyiDene();` hata atmaz. Expected: derleme hatası (SqlVeriDeposu yok).
- [ ] **Step 4:** `IVeriDeposu`, `KayitDonusturucu`, `VeritabaniHatasi` ekle; `CsvVeriDeposu : IVeriDeposu` ve dönüştürücüyü kullanır. `SqlVeriDeposu(string sunucu, string veritabani)` iskeleti + `BaglantiyiDene()` (master'a bağlanır; `SqlException` → `VeritabaniHatasi("… sunucusuna bağlanılamadı: …")`).
- [ ] **Step 5:** test.ps1 → tüm testler (111 + 1) geçer.

### Task 2: SqlVeriDeposu — şema, yükleme, farkla kayıt

**Files:**
- Modify: `src/NufusKutuphanesi/Veri/SqlVeriDeposu.cs`
- Create: `docs/veritabani/sema.sql` (kodun çalıştırdığı CREATE ifadelerinin aynısı)
- Test: `tests/NufusKutuphanesi.Tests/SqlDepoTestleri.cs`

**Interfaces:**
- Produces: `SqlVeriDeposu : IVeriDeposu` with `string Sunucu`, `string Veritabani`, `void BaglantiyiDene()`, `void SemayiHazirla()` (veritabanı yoksa `CREATE DATABASE … COLLATE Turkish_CI_AS`; eksik tabloları oluşturur; var olan tabloda beklenen sütun eksikse `VeritabaniHatasi("…uyumsuz; NufusKayitDemo veritabanını silip yeniden açın")`), `bool VeriVarMi()` (Personeller veya Vatandaslar'da satır var), `NufusMudurlugu Yukle(Gunlukcu?)` (bozuk satır atlanır + UYARI, CSV ile aynı kural), `void Kaydet(NufusMudurlugu m)`, `int SonKayittaYazilanSatir`, `void VeritabaniniSil()`.
- Kaydet kuralı: `m` son yüklenen/kaydedilen nesneyle aynı referans değilse tam değiştirme (ilişkileri NULL'la, tüm satırları sil, hepsini ekle); aynıysa fark: yeni/değişen personel, yeni vatandaş (ilişkisiz INSERT), değişen vatandaş (UPDATE), silinen vatandaş (kendisine işaret eden ilişkileri NULL'la, DELETE), sonra yeni/değişen vatandaşların ilişki sütunları UPDATE, sonra `IslemKayitlari`'na özet sayısından sonraki kayıtlar INSERT. Commit sonrası özet (`Dictionary<string,string[]>`) güncellenir.

Tests (her biri kendi `SqlTestVeritabani`'sı ile; `SemayiHazirla` sonrası):
- [ ] **Step 1: Failing tests:**
  - `Semayi_Hazirla_TablolariOlusturur` — üç tablo var; ikinci çağrı hata vermez; `VeriVarMi()==false`.
  - `Kaydet_SonraYukle_AyniVeri` — `SahteVeriUretici(11).Uret(20)` + bir işlem; yeni depo nesnesiyle `Yukle`; her vatandaşın `KayitDonusturucu.VatandasAlanlari` dizisi eşit, personel ve işlem kaydı sayıları/alanları eşit.
  - `Kaydet_OzelKarakterler_AynenSaklanir` — adres detayı `"O'Brien Sok.; No: 1 -- DROP TABLE Vatandaslar"`, meslek `"Işık Öğretmeni"` → yükleyince aynı; tablo duruyor.
  - `IkinciKaydet_YalnizDegisenleriYazar` — kaydet; bir adres değişikliği; tekrar kaydet → `SonKayittaYazilanSatir == 2` (1 vatandaş + 1 işlem kaydı).
  - `Kaydet_YeniEvliCift_IliskilerYazilir` — iki yeni bekâr ekle + evlilik işlemi, tek kaydet → yükleyince `Es` karşılıklı.
  - `Kaydet_SilinenKisi_Silinir` — müdür `Sil` → kaydet → yükleyince yok.
  - `Kaydet_YeniMudurluk_TumVeriyiDegistirir` — kaydet(A), kaydet(B farklı tohum) → yükleyince yalnızca B'nin T.C.'leri.
  - `Kaydet_BasarisizOlunca_SonrakiKayitFarkiYazar` — kaydet; adres değişikliği; veritabanını `SINGLE_USER`/başka bağlantıyla kilitle ya da sunucu adını geçici bozuk bir depoya ver → `Kaydet` hata atar; düzgün depoyla tekrar kaydet → değişiklik yazılmış. (Kurucu: hatayı tetiklemenin en basit güvenilir yolu.)
  - `Kaydet_HataOlursaHicbirSeyYazilmaz` — kaydedilecek veride FK'yı bozan durum (ör. var olmayan `AnneTc`) → hata; veritabanı önceki haliyle aynı.
  - `Yukle_BozukSatiriAtlar` — doğrudan SQL ile geçersiz T.C.'li satır ekle → `Yukle` çökmez, satır yok, günlükte UYARI.
  - `Sema_EksikSutun_AcikHataVerir` — bir sütunu `ALTER TABLE … DROP COLUMN` ile sil → `SemayiHazirla` `VeritabaniHatasi` atar, mesajda "uyumsuz".
  Expected: hepsi FAIL.
- [ ] **Step 2:** `SqlVeriDeposu`'yu uygula; `docs/veritabani/sema.sql` yaz.
- [ ] **Step 3:** test.ps1 → tümü geçer.

### Task 3: Eski CSV verisinin içe aktarılması

**Files:**
- Create: `src/NufusKutuphanesi/Veri/VeriAktarici.cs`
- Test: `tests/NufusKutuphanesi.Tests/SqlDepoTestleri.cs`

**Interfaces:**
- Produces: `public static class VeriAktarici { public static NufusMudurlugu CsvdenAktar(CsvVeriDeposu csv, SqlVeriDeposu sql, Gunlukcu? gunluk = null); }` — CSV'yi yükler, var olmayan kişiyi gösteren Anne/Baba/Es'i boşaltır (UYARI), var olmayan personelin işlem kaydını atlar (UYARI), SQL'e kaydeder, başarılıysa `Klasor`'deki üç CSV'yi `*.aktarildi` yapar.

- [ ] **Step 1: Failing tests:** `CsvdenAktar_TumVeriAktarilir` (sayılar eşit, CSV dosyaları `.aktarildi` oldu, `csv.VeriVarMi()==false`), `CsvdenAktar_KopukIliskiBosaltilir` (bir vatandaşın `AnneTc`'si var olmayan geçerli bir T.C. → aktarılır, `AnneTc==null`, günlükte UYARI). Expected: FAIL.
- [ ] **Step 2:** Uygula. **Step 3:** test.ps1 → tümü geçer.

### Task 4: Uygulamanın SQL'e bağlanması

**Files:**
- Create: `src/NufusKayitUygulamasi/Ayarlar.cs`, `src/NufusKayitUygulamasi/Formlar/SunucuAyarlariFormu.cs` (+ Designer)
- Modify: `Program.cs`, `Oturum.cs`, `Formlar/GirisFormu.cs` (+ Designer), `Formlar/AnaForm.cs` (+ Designer, Ikonlar), `OtomatikKontrol.cs`

**Interfaces:**
- Consumes: Task 1–3.
- Produces: `Ayarlar { string Sunucu = ".\\SQLEXPRESS"; string Veritabani = "NufusKayitDemo"; static Ayarlar Yukle(string yol); void Kaydet(string yol); }` (System.Text.Json; dosya `AppContext.BaseDirectory\ayarlar.json`; okunamazsa varsayılan).
- `Oturum.Depo` türü `IVeriDeposu`.
- `SunucuAyarlariFormu(Ayarlar a, string? hataMesaji)`: sunucu ve veritabanı kutuları, "Bağlantıyı Dene" (sonucu etikette gösterir), Kaydet (OK) / Çık (Cancel).
- `GirisFormu`: "Sunucu: X / Y" etiketi + "Sunucu Ayarları" düğmesi; ayar değişince `DialogResult.Retry` döner.
- Program akışı: döngü { ayarları oku → `SemayiHazirla` (VeritabaniHatasi → SunucuAyarlariFormu; Cancel → çık) → `VeriVarMi` değilse: `Veri/` CSV varsa `VeriAktarici.CsvdenAktar`, yoksa `Kaydet(SahteVeriUretici(2026).Uret())` → `Yukle` → giriş (Retry → döngü başı) }. `sistem.log` `Veri/` klasöründe kalır.
- AnaForm: Sistem sayfasına "CSV'ye Dışa Aktar" (FolderBrowserDialog → `new CsvVeriDeposu(klasor).Kaydet(M)`); durum çubuğunda "Sunucu: …"; Veriyi Sıfırla aynen (yeni nesne → tam değiştirme).
- OtomatikKontrol: `NufusKontrol_<guid>` veritabanında taze veri; `Disk()` → `new SqlVeriDeposu(sunucu, ad).Yukle()`; sonda `VeritabaniniSil()`. Yeni kontroller: `sunucu-ayarlari` görüntüsü, `akis-csv-disa-aktar` (geçici klasöre aktarır, `vatandaslar.csv` satır sayısı = vatandaş sayısı + 1).

- [ ] **Step 1: Failing check:** OtomatikKontrol'e `akis-csv-disa-aktar` ve `sunucu-ayarlari` ekle → derleme hatası/HATA. 
- [ ] **Step 2:** Uygula. **Step 3:** Debug derle, `--otomatik-kontrol` → exit 0, tüm kontroller OK (önceki 26 + yeni); `sunucu-ayarlari.png` ve ana form görüntüsüne bak. test.ps1 → tümü geçer.
- [ ] **Step 4:** Gerçek açılış: uygulamayı normal başlat, `NufusKayitDemo` oluştu mu, `Veri/` CSV'leri `.aktarildi` oldu mu (önceki CSV verisi varsa) kontrol et.

### Task 5: Rapor için şema ve ER diyagramı, README

**Files:**
- Create: `docs/veritabani/er-diyagrami.md` (Mermaid `erDiagram`: üç tablo, sütun türleri, PK/FK, ilişkiler: Vatandaslar anne/baba/eş öz-ilişkileri, Personeller 1–N IslemKayitlari)
- Modify: `README.md` (Kurulum: SQL Server Express adımları, ayarlar.json, sunucu ayarları penceresi; Veritabanı bölümü + ER diyagramı; föy tablosunda Hafta 9 `IVeriDeposu`, Hafta 11 CSV dışa/içe aktarma; Bilinen sınırlamalar güncel)

- [ ] **Step 1:** Yaz; README bağlantılarının gerçek dosyaları gösterdiğini doğrula (önceki kontrol betiği). **Step 2:** test.ps1 + çözüm derlemesi → geçer.
