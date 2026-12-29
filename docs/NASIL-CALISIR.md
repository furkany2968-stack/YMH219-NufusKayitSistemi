# Nüfus Kayıt Sistemi — Neyin nasıl ve neden çalıştığı

Bu not, sunumda ya da hocanın sorularında kodu kendi cümlelerinle anlatabilmen için yazıldı.
Her başlıkta önce **ne** yaptığı, sonra **nasıl** yaptığı, en sonda da **neden** böyle yapıldığı var.

---

## 1. Büyük resim: üç katman

```
 Formlar (NufusKayitUygulamasi)      ← kullanıcının gördüğü ekranlar
        │  işlem nesnesi gönderir
        ▼
 NufusMudurlugu (NufusKutuphanesi)   ← bütün kurallar burada
        │  IslemYapildi olayı
        ▼
 SqlVeriDeposu → SQL Server          ← verinin kalıcı olarak saklandığı yer
```

- **Sınıf kütüphanesi (`NufusKutuphanesi`)**: Kişiler, işlemler ve kurallar burada. İçinde tek bir form ya da düğme yok.
- **WinForms uygulaması (`NufusKayitUygulamasi`)**: Yalnızca ekranlar. Kullanıcıdan bilgiyi alır, kütüphaneye verir, sonucu gösterir.
- **Testler (`NufusKutuphanesi.Tests`)**: 145 test. Kuralları ekran açmadan dener.

**Neden böyle?** Kurallar arayüzden ayrı olduğu için "18 yaşından küçük evlenemez" kuralını program açmadan, bir test
yazarak saniyeler içinde deneyebiliyoruz. Yarın arayüz web olsa kurallar aynen kullanılabilir.

---

## 2. Kişiler: kalıtım ve kapsülleme

```
        Kisi  (abstract)          Ad, Soyad, TamAd(), Tanim() (abstract)
        ├── Vatandas              Tc, DogumTarihi, AnneTc, BabaTc, EsTc, Adres, MedeniHal ...
        └── Personel              KullaniciAdi, Yetki, SifreOzeti
```

- **`Kisi` soyut (abstract) sınıf**: `new Kisi(...)` yazılamaz. Ortak olan ad/soyad burada bir kez yazılır, iki sınıf da devralır.
- **Kapsülleme**: `Ad` property'sinin `set` kısmı ismi denetler. Rakam içeren ya da 2 harften kısa bir ad atanmaya
  çalışılırsa `GecersizVeriHatasi` fırlatılır. Yani bozuk isimli bir kişi nesnesi **hiç oluşamaz**.
- **`Tanim()`** abstract metottur: Vatandas "Vatandaş", Personel "Nüfus Müdürü/Memuru" döner (override).
- **Statik üye**: `Kisi.OlusturulanNesneSayisi`; nesneye değil sınıfa aittir.

**Neden?** Kural nesnenin içinde olunca, programın hangi yerinden gelinirse gelinsin bozuk veri girilemez. Denetimi
her formda ayrı ayrı yazmak gerekmez.

---

## 3. T.C. Kimlik No: `struct` ve algoritma

`TcKimlik` bir **struct**tır (değer tipi). Oluşturulurken numarayı denetler; geçersizse nesne oluşmaz.

Kurallar (`TcKimlik.GecerliMi`):
1. 11 hane, ilk hane 0 olamaz (Regex: `^[1-9][0-9]{10}`).
2. 10. hane = ((1.+3.+5.+7.+9. haneler) × 7 − (2.+4.+6.+8. haneler)) mod 10
3. 11. hane = (ilk 10 hanenin toplamı) mod 10

`Uret()` ilk 9 haneyi rastgele seçer, son ikisini bu formülle hesaplar. Bu yüzden sahte numaralar **algoritmaya uygun**
ama gerçek kimseye ait değil. `==` ve `!=` operatörleri aşırı yüklendi (operatör overloading).

**Neden struct?** Bir numara sadece bir değerdir; kopyalandığında iki ayrı kopya olması doğaldır.
Küçük not: C#'ta negatif sayının modu negatif çıkar; kodda `if (sonuc < 0) sonuc += 10;` bu yüzden var.

---

## 4. İşlemler: soyut sınıf + çok biçimlilik (projenin kalbi)

```
        Islem  (abstract)   Tarih, Dogrula(), Uygula(), Aciklama()
        ├── DogumIslemi
        ├── EvlilikIslemi
        ├── BosanmaIslemi
        ├── OlumIslemi
        └── AdresDegisikligiIslemi
```

Her işlem iki şeyi kendine göre yazar (override):

| Metot | Görevi | Örnek (Evlilik) |
|---|---|---|
| `Dogrula(m)` | Kurallara uymuyorsa hata fırlatır. **Hiçbir veriyi değiştirmez.** | İkisi de sağ mı, bekâr mı, 18 yaşında mı, farklı cinsiyette mi, yakın akraba değil mi? |
| `Uygula(m)` | Değişikliği yapar. | Kadının kızlık soyadını sakla, kocanın soyadını ver, iki tarafı "Evli" yap, EsTc'leri bağla. |

`NufusMudurlugu.IslemYap(islem, yapan)` metodu **hangi işlem gelirse gelsin aynı kodla** çalışır:

```csharp
islem.Dogrula(this);        // önce: kural bozuksa burada hata çıkar, hiçbir şey değişmez
islem.Uygula(this);         // sonra: değişiklik yapılır
işlem kaydı eklenir;        // kim, ne zaman, ne yaptı
IslemYapildi olayı tetiklenir;
```

**Neden?** Bu çok biçimliliktir (polymorphism). Yeni bir işlem (ör. "Vatandaşlık Alma") eklemek için yalnızca yeni bir
sınıf yazılır; `IslemYap` hiç değişmez. **Önce doğrula, sonra uygula** sırası sayesinde yarım kalmış bir işlem olmaz:
kural bozuksa daha hiçbir şeye dokunulmamıştır.

### İşlemlerin kuralları kısaca
- **Doğum**: Anne kadın olmalı, doğumda hayatta ve en az 15 yaşında olmalı. Baba en fazla 10 ay önce vefat etmiş
  olabilir. Bebeğe yeni ve benzersiz bir T.C. verilir; soyadı babadan (yoksa anneden), adresi anneden alınır.
- **Evlilik**: Yukarıdaki tablo. Yakın akraba: ebeveyn-çocuk, kardeş, büyükanne/büyükbaba-torun, amca/hala/dayı/teyze-yeğen
  (`NufusMudurlugu.YakinAkrabaMi`).
- **Boşanma**: İki taraf "Boşanmış" olur, kadın kızlık soyadına döner.
- **Ölüm**: Kişi vefat etmiş işaretlenir; evliyse yaşayan eşi "Dul" olur.
- **Adres değişikliği**: İstenirse aynı adreste oturan herkes birlikte taşınır.
- Ortak kural (`Islem.GelecekTarihKontrol`): olay tarihi gelecekte olamaz.

---

## 5. `NufusMudurlugu`: merkezdeki sınıf

İçinde şunlar var:
- `Depo<Vatandas>` ve `Depo<Personel>`: kişiler
- `List<IslemKaydi>`: yapılan bütün işlemler
- Aile sorguları: `Anne`, `Baba`, `Es`, `Cocuklar`, `Kardesler`, `HaneGetir` (aynı adreste oturanlar)
- `Ara`, `GirisYap`, `IstatistikHesapla`
- Olaylar: `IslemYapildi`, `VatandasEklendi`

Bir indeksleyicisi de var: `m["12345678901"]` yazınca o T.C.'li vatandaş gelir, yoksa `VatandasBulunamadiHatasi` fırlatılır.

---

## 6. Generic depo: `Depo<T>`

```csharp
public class Depo<T> where T : class, IAnahtarli
```

- **Generic**: Aynı sınıf hem `Depo<Vatandas>` hem `Depo<Personel>` olarak kullanılır. Kod bir kez yazılır.
- **Kısıt (`where`)**: Yalnızca `IAnahtarli` arayüzünü uygulayan, yani bir `Anahtar`ı olan sınıflar saklanabilir.
  Vatandaşın anahtarı T.C., personelinki kullanıcı adıdır.
- İçeride **iki yapı** var: hızlı arama için `Dictionary` (T.C. ile anında bulur), sırayı korumak için `List`.
- Aynı anahtar iki kez eklenirse `KayitZatenVarHatasi`, olmayan anahtar istenirse `KayitBulunamadiHatasi` fırlatır.
- Ekleme ve silmede `ElemanEklendi` / `ElemanSilindi` olayları tetiklenir (generic delegate: `DepoOlayHandler<T>`).

---

## 7. Olaylar (event): kayıt nasıl veritabanına gidiyor?

Akış (doğum örneği):

1. Memur Doğum formunda **Kaydet**'e basar.
2. Form bir `DogumIslemi` nesnesi oluşturur ve `Oturum.Mudurluk.IslemYap(islem, memur)` çağırır.
3. Müdürlük doğrular, uygular, işlem kaydını ekler ve **`IslemYapildi` olayını tetikler**.
4. `AnaForm` bu olaya abone olmuştur (`M.IslemYapildi += Mudurluk_IslemYapildi;`).
   Olay gelince günlüğe yazar, **`Oturum.Kaydet()`** ile veritabanına kaydeder ve listeyi yeniler.

**Neden olay?** Sınıf kütüphanesi formları ya da veritabanını tanımaz. Yalnızca "bir işlem yapıldı" diye haber verir;
dinleyen kim varsa o ne yapacağına kendi karar verir. Bağımlılık tek yönlüdür: form kütüphaneyi tanır, kütüphane
formu tanımaz.

**İnce bir ayrıntı (soru gelirse):** Doğum işleminin içinde `VatandasEkle` de çağrılır, o da bir olay doğurur.
Olaylar işlem tamamen bitene kadar **bekletilir** (`OlaylariErtele`), sonra sırayla tetiklenir. Böylece olay işleyicisi
hata verse bile veri yarım kalmaz. Ayrıca `AnaForm`'daki olay işleyicisi hatayı **fırlatmaz, sadece gösterir**:
fırlatsaydı form açık kalır ve kullanıcı Kaydet'e tekrar basıp aynı doğumu iki kez kaydedebilirdi.

---

## 8. Veritabanı: `IVeriDeposu` ve `SqlVeriDeposu`

```csharp
public interface IVeriDeposu
{
    bool VeriVarMi();
    NufusMudurlugu Yukle(...);
    void Kaydet(NufusMudurlugu m);
}
```

İki sınıf bu arayüzü uygular: `SqlVeriDeposu` (asıl kullanılan) ve `CsvVeriDeposu` (dışa aktarma ve eski veriyi
içe almak için). Program verinin nerede durduğunu umursamaz; arayüz üzerinden konuşur.

### Kaydetme nasıl çalışıyor?
- **Transaction**: Bütün yazma işi tek bir transaction içinde yapılır. Herhangi bir satırda hata çıkarsa `Commit`
  yapılmaz, her şey geri alınır. Veritabanında ya hepsi vardır ya hiçbiri.
- **Yalnızca değişenler yazılır**: Program son kayıtta her vatandaşın bir "özetini" hafızada tutar. Kaydederken
  güncel hali bu özetle karşılaştırır; sadece yeni ya da değişen satırları yazar. 600 kişiden 1'i değiştiyse 1 satır gider.
- **SqlBulkCopy**: Değişen satırlar önce geçici bir tabloya (`#Gelen`) toplu kopyalanır, sonra tek komutla güncellenir.
- **Foreign key sırası**: AnneTc, BabaTc, EsTc başka bir vatandaşı gösterir (foreign key). Birbiriyle evli iki yeni kişiyi
  eklerken biri diğerinden önce eklenmek zorunda kalır ve henüz olmayan kişiyi gösteremez. Bu yüzden önce kişiler
  **ilişkisiz** eklenir, ilişkiler ikinci adımda yazılır.
- **Parametreli sorgular**: Değerler SQL metnine yapıştırılmaz, `@tc`, `@ad` gibi parametrelerle gönderilir.
  Bu, SQL enjeksiyonunu engeller.
- **Hata olursa**: `SqlException`, kendi hatamız olan `VeritabaniHatasi`na çevrilir ve kullanıcıya "Kaydedilemedi" mesajı
  gösterilir. Özet güncellenmediği için değişiklik kaybolmaz; sunucu düzelince bir sonraki kayıtta yeniden yazılır.
  Kaydedilmemiş veri varken programdan çıkılırsa kullanıcı uyarılır.

### Tablolar
| Tablo | Anahtar | Not |
|---|---|---|
| Vatandaslar | Tc | AnneTc, BabaTc, EsTc aynı tabloyu gösterir (öz-ilişki) |
| Personeller | KullaniciAdi | Şifre tuzlu PBKDF2 özeti olarak |
| IslemKayitlari | Id (otomatik artan) | `Tc` bilerek foreign key değil: silinen kişinin geçmişi kaybolmasın |

---

## 9. Program açılışı (`Program.Main`)

1. `ayarlar.json` okunur (sunucu: `.\SQLEXPRESS`, veritabanı: `NufusKayitDemo`).
2. `SemayiHazirla()`: Veritabanı ve tablolar yoksa oluşturulur.
3. Veri varsa yüklenir. Yoksa eski CSV dosyaları varsa onlar aktarılır, o da yoksa ~600 kişilik sahte veri üretilir.
4. Sunucuya bağlanılamazsa **Sunucu Ayarları** penceresi açılır.
5. **Giriş formu**: 3 hatalı denemede program kapanır.
6. **Ana form** açılır.

---

## 10. Güvenlik: şifreler

Şifre veritabanında **açık metin olarak değil**, PBKDF2 özeti olarak durur (`Personel.Ozetle`). Girişte yazılan şifrenin
özeti aynı tuzla yeniden hesaplanır ve saklananla karşılaştırılır (`Personel.SifreDogruMu`).

- **Tuz (salt)**: Her şifreye eklenen rastgele 16 bayt. Aynı şifreyi kullanan iki kişinin özeti farklı olur, hazır özet
  tabloları işe yaramaz.
- **600.000 tekrar**: Hesap bilerek yavaşlatılır. Düz SHA-256 ile saniyede milyonlarca şifre denenebilir; bununla
  tek bir deneme bile fark edilir süre alır.
- **Eski hesaplar**: Önceki sürümün SHA-256 özeti kabul edilir ve doğru şifreyle ilk girişte yenisine çevrilir.
- **CSV'ye Dışa Aktar** şifre özetlerini yazmaz (`CsvVeriDeposu.DisaAktar`); yoksa memur, müdürün özetini alıp kırmayı deneyebilirdi.

---

## 11. Kendi hata sınıflarımız

```
Exception
 └── NufusHatasi
      ├── GecersizTcKimlikHatasi
      ├── GecersizVeriHatasi        (bozuk ad, telefon ...)
      ├── GecersizIslemHatasi       (kural ihlali: "zaten evli")
      ├── VatandasBulunamadiHatasi
      ├── KayitZatenVarHatasi / KayitBulunamadiHatasi
      └── VeritabaniHatasi
```

`Mesaj.Hata(ex)` hatanın türüne bakar:
- `NufusHatasi` ise bu **kullanıcının düzeltebileceği** bir şeydir; mesaj olduğu gibi gösterilir.
- `VeritabaniHatasi` ise "Kaydedilemedi" başlığıyla gösterilir.
- Diğer her şey **beklenmeyen hata**dır; ayrıca günlüğe (`sistem.log`) yazılır.

**Neden?** Kullanıcıya "NullReferenceException" yerine "Ahmet YILMAZ zaten evli." demek için.

---

## 12. Belgeler

`Belge` soyut sınıfı ve `IYazdirilabilir` arayüzü. `NufusKayitOrnegi` ve `AileKayitOrnegi` kendi başlığını ve
gövdesini üretir (`GovdeOlustur` override). Arayüzde bu metin DevExpress XtraReports ile önizlenir, yazdırılır
ya da PDF olarak kaydedilir.

---

## 13. Hangi föy konusu nerede?

| Konu | Yer |
|---|---|
| Sınıf, nesne, property, kapsülleme | `Kisi.Ad` setter'ı, `Vatandas` |
| Yapıcılar (constructor), `base(...)` | `Vatandas : Kisi`, `DogumIslemi : Islem` |
| Statik üye | `Kisi.OlusturulanNesneSayisi` |
| struct, operatör aşırı yükleme | `TcKimlik` |
| Diziler, döngüler | `TcKimlik` haneleri, `IstatistikHesapla` |
| Regex | `TcKimlik`, `MetinYardimcisi` |
| Kalıtım, abstract | `Kisi`, `Islem`, `Belge` |
| Arayüz | `IAnahtarli`, `IVeriDeposu`, `IYazdirilabilir`, `IDogrulanabilir` |
| Çok biçimlilik (override) | `Islem.Dogrula/Uygula`, `Kisi.Tanim` |
| Generic, kısıt | `Depo<T> where T : class, IAnahtarli` |
| Delegate, event | `DepoOlayHandler<T>`, `IslemYapildi` |
| Kendi istisnalarımız | `Hatalar.cs` |
| Dosya işlemleri | `CsvVeriDeposu`, `Gunlukcu` (sistem.log), `ayarlar.json` |
| Windows Forms | `Formlar/` klasörü |

---

## 14. Hocanın sorabileceği sorular ve kısa cevapları

- **"Çok biçimliliği nerede kullandın?"** → `IslemYap(Islem)`; beş farklı işlem aynı metotla çalışıyor, her biri
  kendi `Dogrula`/`Uygula`'sını override ediyor.
- **"Neden `Islem` abstract da interface değil?"** → Ortak kodu var: `Tarih` alanı ve `GelecekTarihKontrol` metodu.
  Interface'te alan (field) ve yapıcı (constructor) olamaz; `Tarih`'i yapıcıda alıp saklamak için soyut sınıf gerekir.
- **"Event kullanmasaydın ne olurdu?"** → Kütüphane formu ya da veritabanını doğrudan çağırmak zorunda kalırdı;
  arayüzden bağımsız olmazdı ve test edilemezdi.
- **"Transaction ne işe yarıyor?"** → Kaydetmenin ortasında hata çıkarsa yarım veri kalmasın; ya hepsi yazılır ya hiçbiri.
- **"SQL enjeksiyonunu nasıl önledin?"** → Bütün sorgular parametreli (`@tc`).
- **"Şifreler nasıl saklanıyor?"** → Tuzlu PBKDF2 özeti (HMAC-SHA256, 600.000 tekrar). Düz SHA-256 çok hızlı olduğu için şifreye uygun değildir.
- **"Generic neden?"** → Aynı depo kodu vatandaş ve personel için tekrar yazılmadan kullanılıyor.
- **"Bir kural nasıl test ediliyor?"** → Test, müdürlük nesnesi kurup kuralı bozan bir işlem gönderiyor ve
  `GecersizIslemHatasi` fırlatıldığını doğruluyor. Ekran açılmıyor.
