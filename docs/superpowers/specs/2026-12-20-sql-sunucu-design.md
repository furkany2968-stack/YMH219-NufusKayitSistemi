# Tasarım: Verilerin SQL Server'a taşınması

Tarih: 2026-12-20 · Durum: kullanıcı onayladı ("Olur devam et")

## Amaç ve neden

Nüfus Kayıt Sistemi (Demo) bugün verilerini üç CSV dosyasında tutuyor. Ders raporu şablonu (YMH219 proje raporu)
"3.2 Veritabanı Tasarımı (ER Diyagramı)" bölümü istiyor. Veriler gerçek bir veritabanı sunucusunda tutulmalı,
tablolar arasındaki ilişkiler (anne, baba, eş) veritabanında gerçek ilişki olarak kurulmalı; ER diyagramı bunlardan çıkacak.

## Hedefler

- Veriler **Microsoft SQL Server Express**'te tutulur (varsayılan sunucu `.\SQLEXPRESS`, veritabanı `NufusKayitDemo`).
- Tablolar: `Vatandaslar`, `Personeller`, `IslemKayitlari`. `AnneTc`, `BabaTc`, `EsTc` → `Vatandaslar(Tc)` foreign key;
  `IslemKayitlari.Personel` → `Personeller(KullaniciAdi)` foreign key.
- Her işlem **tek transaction** ile kaydedilir: hata olursa veritabanında hiçbir şey yarım kalmaz.
- Her işlemde tüm veri yeniden yazılmaz; yalnızca **değişen, eklenen ve silinen** satırlar yazılır.
- İlk açılışta veritabanı/tablolar yoksa program oluşturur. Veritabanı boşsa: `Veri/` klasöründe eski CSV verisi varsa
  onu içe aktarır, yoksa sahte veri üretir (tohum 2026).
- Sunucu adresi değiştirilebilir: giriş ekranında sunucu adı görünür, "Sunucu Ayarları" ile değiştirilip bağlantı
  denenebilir; ayar `ayarlar.json` dosyasına yazılır. Sunucuya bağlanılamazsa program çökmez, ayar penceresini açar.
- CSV kalır: **Sistem › CSV'ye Dışa Aktar** (Hafta 11 dosya işlemleri görünür kalır) ve eski veriyi içe aktarma.
- Mevcut 111 test aynen geçer; SQL deposu için yeni testler eklenir.
- Rapor için: `docs/veritabani/sema.sql` (tablo tanımları) ve ER diyagramı (README'de ve ayrı dosyada).

## Hedef olmayanlar

- İstemci–sunucu (web API) mimarisi, aynı anda birden çok kullanıcının aynı veriyi düzenlemesi.
- Entity Framework. (ADO.NET, parametreli `SqlCommand` ile; ders konularına daha yakın ve ne yapıldığı açıkça görünür.)
- SQL kullanıcı adı/şifre ile giriş: Windows kimlik doğrulaması kullanılır.
- Setup (.exe) — kullanıcı gerekmediğini söyledi.

## Anti-hedefler (çalışsa bile başarısızlık sayılır)

- Herhangi bir sorguda kullanıcı metninin SQL'e birleştirilmesi (SQL injection) — her değer parametreyle gider.
- Bir işlemin bellekte yapılıp veritabanına yarım yazılması.
- İş kurallarının (NufusMudurlugu, İşlemler) veritabanına bağımlı hale gelmesi — kütüphanenin kuralları depodan bağımsız kalır.
- Gerçek veriye (kullanıcının veritabanına) testlerin veya otomatik kontrolün dokunması.

## Kısıtlar

- .NET 10, mevcut çözüm yapısı; paket: `Microsoft.Data.SqlClient` (nuget.org).
- Bilgisayarda şu an SQL Server kurulu değil: kullanıcı **SQL Server Express**'i kurar (örnek adı `SQLEXPRESS`).
- Türkçe metin: `nvarchar`; veritabanı karşılaştırması `Turkish_CI_AS`.

## Yaklaşımlar

1. **ADO.NET + depo arayüzü (seçilen).** `IVeriDeposu` arayüzü (VeriVarMi, Yukle, Kaydet); `CsvVeriDeposu` ve yeni
   `SqlVeriDeposu` bunu uygular (Hafta 9: arayüz ve çok biçimlilik). SQL deposu son yükleme/kayıttaki satırların bir
   özetini tutar; `Kaydet` farkı bulur, tek transaction'da INSERT/UPDATE/DELETE yapar. Kurallar ve formlar değişmez.
2. **Entity Framework Core.** Daha az SQL yazılır; ama modeller (doğrulamalı özellikler, struct TcKimlik) EF'e uydurulmalı,
   kütüphane EF'e bağımlı olur, derste görülmeyen çok şey eklenir. Reddedildi.
3. **İşlem başına doğrudan SQL** (her işlem sınıfı kendi UPDATE'ini yazar). Değişen satırlar kesin bilinir ama iş kuralları
   veritabanına bağımlı olur (anti-hedef). Reddedildi.

## Tasarımın ayrıntıları

- **Şema:** `Vatandaslar(Tc char(11) PK, Ad, Soyad, Cinsiyet, DogumTarihi date, DogumYeri, AnneTc/BabaTc/EsTc char(11) NULL FK,
  MedeniHal, KanGrubu, Meslek, KizlikSoyadi NULL, Il, Ilce, Mahalle, AdresDetay, OlumTarihi date NULL, Telefon NULL, Eposta NULL)`;
  `Personeller(KullaniciAdi PK, Ad, Soyad, Yetki, SifreOzeti)`; `IslemKayitlari(Id int IDENTITY PK, Tarih datetime2, Tur, Tc char(11),
  Aciklama, Personel FK)`. Enum'lar metin olarak (CSV ile aynı). `IslemKayitlari.Tc` foreign key değildir: silinen bir kaydın
  işlem geçmişi korunur.
- **Karşılıklı eş ilişkisi:** iki kişi birbirine eş olarak bağlı; kaydetmede önce ilişki sütunları olmadan satırlar yazılır,
  sonra ilişki sütunları güncellenir (aynı transaction). Silmede önce ilişkiler temizlenir.
- **Hata durumu:** transaction geri alınır, özet güncellenmez, hata kullanıcıya gösterilir (bugünkü kayıt hatasıyla aynı yol);
  sonraki kayıtta fark yeniden yazılır.
- **Sunucu yoksa:** "Sunucuya bağlanılamadı" mesajı + Sunucu Ayarları penceresi (sunucu adı, "Bağlantıyı Dene", Kaydet/Çık).
- **Testler:** SQL testleri her çalıştırmada kendine özel geçici veritabanı (`NufusTest_<guid>`) oluşturup sonunda siler.
  Sunucu adresi `NUFUS_TEST_SUNUCU` ortam değişkeninden, yoksa `.\SQLEXPRESS`. Sunucu yoksa SQL testleri açık mesajla başarısız olur.
- **Otomatik kontrol (Debug):** kendi geçici veritabanında çalışır, sonunda siler.

## Kurucuya bırakılanlar

- Sınıf/dosya adları ve SQL'in tam metni; `ayarlar.json` biçimi; Sunucu Ayarları penceresinin yerleşimi.
- Özet/fark algoritmasının ayrıntısı (ör. satır alanlarının dizi olarak karşılaştırılması).

## Kurucu kontrolünden sonra verilen kararlar (Claude'un kararları)

1. **Eski CSV'de bozuk ilişki:** içe aktarmada, var olmayan bir kişiyi gösteren `AnneTc`/`BabaTc`/`EsTc` boşaltılır
   (eşi bulunamayan kişinin medeni hali değiştirilmez); var olmayan personelin işlem kaydı atlanır. Her biri `sistem.log`'a
   uyarı olarak yazılır. Bozuk satırlar bugünkü gibi atlanır ve `.bak` yedeği alınır. İçe aktarma bunun dışında durmaz.
2. **Dışa aktarma ve yeniden içe aktarma:** "CSV'ye Dışa Aktar" kullanıcının seçtiği klasöre yazar. Başarılı içe aktarmadan
   sonra `Veri/` içindeki CSV dosyaları `*.aktarildi` olarak yeniden adlandırılır, böylece bir daha içe aktarılmaz.
   "Veritabanı boş" = `Personeller` ve `Vatandaslar` tablolarının ikisi de boş.
3. **Testlerin kabul çizgisi:** iş, kullanıcı SQL Server Express'i kurduktan sonra SQL testleri dahil tüm testler o sunucuda
   geçtiğinde tamamlanmış sayılır. Sunucu yokken SQL testleri açık mesajla başarısız olur (atlanmaz).
4. **Fark algoritması:** işlem kayıtları yalnızca eklenir (uygulama hiçbirini düzeltmez/silmez); fark sayıya göre bulunur.
   Personel uygulamada silinmez/yeniden adlandırılmaz; personelde fark yalnızca ekleme/güncelleme. Veriyi Sıfırla tüm
   tabloları tek transaction'da boşaltıp yeniden yazar.
5. **Eksik/farklı şema:** eksik tablo oluşturulur. Var olan bir tabloda beklenen sütun yoksa program açık bir hata verir
   ("veritabanı bu sürümle uyumsuz; NufusKayitDemo veritabanını silip yeniden açın"); otomatik göç (migration) yapılmaz.
6. **Arayüz:** `IVeriDeposu { bool VeriVarMi(); NufusMudurlugu Yukle(Gunlukcu? gunluk = null); void Kaydet(NufusMudurlugu m); }`.
   `CsvVeriDeposu` imzaları korunur, mevcut testler değişmeden geçer. `Klasor` yalnız CSV deposunda kalır; uygulama
   `Oturum.Depo`'yu `IVeriDeposu` olarak tutar. Otomatik kontrol diskten yükleme yerine kendi geçici veritabanından yükler.
