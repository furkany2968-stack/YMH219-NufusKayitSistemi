# Nüfus Kayıt Sistemi (Demo)

YMH219 Nesne Tabanlı Programlama dersi için hazırlanmış, **sahte verilerle gerçekten çalışan** bir nüfus müdürlüğü masaüstü uygulaması.
C# (.NET 10) ve DevExpress WinForms 26.2 ile yazılmıştır.

> **Uyarı:** Bu bir eğitim projesidir. Tüm kişiler, T.C. kimlik numaraları ve adresler rastgele üretilmiştir;
> gerçek bir kurumla ilgisi yoktur. Üretilen her belgenin altında "DEMO" uyarısı bulunur.

| | |
|---|---|
| Öğrenci adı soyadı | Furkan Yılmaz |
| Öğrenci numarası | 250541085 |
| **Proje raporu** | **[PDF](docs/rapor/Nufus-Kayit-Sistemi-Rapor.pdf)** · **[Word](docs/rapor/Nufus-Kayit-Sistemi-Rapor.docx)** |

## Ekran görüntüleri

![Ana pencere](docs/ekran/ana-form.png)

![Vatandaş kartı — aile sekmesi](docs/ekran/vatandas-karti.png)

![İstatistikler](docs/ekran/istatistik.png)

## Neler yapılabiliyor?

- **Giriş:** iki demo hesap (memur, müdür). Üç hatalı denemede program kapanır.
- **Vatandaş listesi:** ~600 kişi, ad/soyad/T.C. ile anlık arama, sütuna göre sıralama ve gruplama, vefat edenleri gizleme/gösterme.
- **Akıllı Arama (yapay zekâ):** "Elazığ'da yaşayan 60 yaş üstü evli kadınlar" gibi bir Türkçe cümleyle arama. İnternet ve API anahtarı ister; yoksa yalnız bu özellik çalışmaz.
- **Vatandaş kartı:** kimlik, adres, aile (anne, baba, eş, çocuklar, kardeşler), hane ve işlem geçmişi sekmeleri. Aile listesinde bir kişiye çift tıklayınca onun kartı açılır.
- **Nüfus olayları:**
  - **Doğum:** bebeğe geçerli ve benzersiz bir T.C. numarası verilir. Soyadı babadan (baba yoksa anneden), adresi anneden alınır.
  - **Evlilik:** iki taraf da 18 yaşını doldurmuş, sağ ve farklı cinsiyette olmalı; yakın akrabalar evlenemez. Kadın kocasının soyadını alır, önceki soyadı saklanır.
  - **Boşanma:** iki taraf "Boşanmış" olur, kadın önceki soyadına döner.
  - **Ölüm:** yaşayan eşin medeni hali "Dul" olur.
  - **Adres değişikliği:** istenirse hanedeki herkes birlikte taşınır.
- **Kayıt düzeltme** (memur) ve **kayıt silme** (yalnızca müdür, kişiye bağlı kayıt yoksa).
- **Belgeler:** Nüfus Kayıt Örneği ve Aile Kayıt Örneği; DevExpress önizlemesinden yazdırılabilir veya PDF olarak kaydedilebilir.
- **İstatistikler:** özet sayılar, ortalama ve ortanca (medyan) yaş, cinsiyet / yaş grubu / il grafikleri.
- **İşlem günlüğü:** yapılan tüm işlemler ve sistem günlüğü (`sistem.log`).
- Her işlemden sonra veriler **SQL Server** veritabanına kaydedilir (yalnız değişen satırlar, tek transaction içinde). Program kapatılıp açılınca kaldığı yerden devam eder.
- **CSV'ye Dışa Aktar** (Sistem sayfası): tüm veri seçilen klasöre CSV dosyaları olarak yazılır. Şifre özetleri yazılmaz; bu yüzden dosyalar programa geri yüklenemez.

## Kurulum ve çalıştırma

Gerekenler:
- .NET 10 SDK
- Visual Studio 2026 (veya `dotnet` komut satırı)
- DevExpress 26.2 (WinForms + Reporting). Kurulumla gelen yerel NuGet klasörü `nuget.config` içinde tanımlıdır.
- SQL Server Express (2025 veya yakın bir sürüm), Windows kimlik doğrulamasıyla. Varsayılan örnek adı `SQLEXPRESS`'tir.

### SQL Server kurulumu

1. Microsoft'un sitesinden **SQL Server Express**'i indirin ve **Basic** kurulumu seçin. Örnek adı `SQLEXPRESS` olarak kalsın.
2. Kurulum sonunda Windows kullanıcınız sunucuda yetkili olur; ayrıca kullanıcı veya şifre gerekmez.
3. Veritabanını elle oluşturmanız gerekmez. Program ilk açılışta `NufusKayitDemo` veritabanını ve tablolarını kendisi oluşturur.
   İstenirse aynı tablolar [docs/veritabani/sema.sql](docs/veritabani/sema.sql) betiğiyle de oluşturulabilir.

> NVMe diskli bazı bilgisayarlarda kurulum "Wait on the Database Engine recovery handle failed" hatasıyla durabilir.
> Bu, diskin sektör boyutundan kaynaklanan bilinen bir sorundur. Microsoft'un "SQL Server ve Windows 11 disk sektör boyutu"
> sorun giderme makalesindeki `ForcedPhysicalSectorSizeInBytes` kayıt defteri ayarı yapılıp bilgisayar yeniden başlatıldıktan sonra kurulum tekrarlanır.

```powershell
dotnet build NufusKayitSistemi.sln
dotnet test tests\NufusKutuphanesi.Tests
dotnet run --project src\NufusKayitUygulamasi
```

Visual Studio'da `NufusKayitSistemi.sln` açılıp **NufusKayitUygulamasi** başlangıç projesi yapılarak F5 ile de çalıştırılabilir.

Bağlantı ayarları programın yanındaki `ayarlar.json` dosyasındadır (dosya yoksa `.\SQLEXPRESS` / `NufusKayitDemo` kullanılır).
Sunucuya bağlanılamazsa **Sunucu Ayarları** penceresi açılır; giriş ekranındaki **Sunucu Ayarları** düğmesiyle de değiştirilebilir.
**Bağlantıyı Dene** ayarı kaydetmeden sunucuyu dener.

İlk açılışta veritabanı boşsa:
- Programın `Veri/` klasöründe eski sürümden kalan CSV dosyaları varsa bunlar veritabanına aktarılır. Var olmayan kişiyi gösteren anne/baba/eş bağlantısı boşaltılır ve günlüğe yazılır. Aktarılan dosyalar `.aktarildi` uzantısıyla saklanır.
- Yoksa 2026 tohumuyla sahte veri üretilir (her seferinde aynı veri).

`Veri/sistem.log` sistem günlüğü olarak kalır.
Ribbon › Sistem › **Veriyi Sıfırla** (müdür) ile başlangıç verisine dönülür.

### Demo giriş bilgileri

| Kullanıcı | Şifre | Yetki |
|---|---|---|
| `memur` | `Memur2026!` | Nüfus memuru: kayıt ve işlemler |
| `mudur` | `Mudur2026!` | Nüfus müdürü: ek olarak kayıt silme ve veriyi sıfırlama |

Şifreler veritabanında açık olarak değil, tuzlu PBKDF2 özeti olarak saklanır (HMAC-SHA256, 600.000 tekrar). Önceki sürümün SHA-256 özetleri doğru şifreyle ilk girişte kendiliğinden yenilenir.

### Akıllı Arama için API anahtarı

Akıllı Arama, cümleyi Google Gemini ile filtreye çevirir; aramayı program kendisi yapar. İnternete yalnız yazılan cümle gider, kayıtlar gitmez. T.C. numarası içeren cümle gönderilmez.
Ücretsiz kullanımda Google gönderilen cümleleri ürünlerini geliştirmek için kullanabilir; gerçek kişi bilgisi yazmayın.

1. https://aistudio.google.com/apikey adresinden bir API anahtarı alın.
2. Windows'ta `GEMINI_API_KEY` adlı kullanıcı ortam değişkenine yazın.

Anahtar programda ya da depoda saklanmaz. Önce `gemini-3.8-flash` denenir; yoğunsa `gemini-3.5-flash-lite` kullanılır.

## Veritabanı

Üç tablo vardır: `Vatandaslar`, `Personeller`, `IslemKayitlari`. Sütunlar, anahtarlar ve ilişkiler için ER diyagramına bakın:
[docs/veritabani/er-diyagrami.md](docs/veritabani/er-diyagrami.md).

- Erişim ADO.NET (`Microsoft.Data.SqlClient`) ile yapılır; tüm sorgular parametrelidir.
- Anne, baba ve eş bağlantıları foreign key'dir; veritabanı var olmayan bir kişiyi göstermeye izin vermez.
- Her kaydetme tek bir transaction'dır. Bir hata olursa hiçbir değişiklik yazılmaz ve kullanıcıya anlaşılır bir mesaj gösterilir.

## Proje yapısı

```
NufusKayitSistemi.sln
├─ src/NufusKutuphanesi/        Sınıf kütüphanesi (.dll) — tüm iş kuralları, arayüzden bağımsız
│  ├─ Modeller/                 Kisi, Vatandas, Personel, Adres, Hane, TcKimlik, enum'lar, arayüzler
│  ├─ Islemler/                 Islem (abstract) + Dogum/Evlilik/Bosanma/Olum/AdresDegisikligi, Kayit
│  ├─ Veri/                     IVeriDeposu, SqlVeriDeposu, CsvVeriDeposu, VeriAktarici, Depo<T>, SahteVeriUretici
│  ├─ AkilliArama/              AramaFiltresi, IAramaCevirici, GeminiAramaCevirici
│  ├─ Belgeler/                 Belge (abstract), NufusKayitOrnegi, AileKayitOrnegi
│  ├─ Gunluk/                   Gunlukcu, Kayit (sistem.log)
│  ├─ Hatalar/                  NufusHatasi ve türevleri
│  ├─ Yardimcilar/              MetinYardimcisi (Regex), Istatistik (dizi metotları)
│  └─ NufusMudurlugu.cs         Merkezi servis: indeksleyici, arama, aile ilişkileri, olaylar
├─ src/NufusKayitUygulamasi/    DevExpress WinForms arayüzü
│  ├─ Formlar/                  GirisFormu, SunucuAyarlariFormu, AnaForm (Ribbon), VatandasKartiFormu, işlem formları...
│  ├─ Kontroller/               TcSecici, AdresGirisi (UserControl)
│  └─ Raporlar/                 BelgeRaporu (XtraReport)
├─ tests/NufusKutuphanesi.Tests/ xUnit testleri (179 test)
└─ docs/veritabani/             sema.sql ve ER diyagramı
```

## Föylerdeki konuların kullanıldığı yerler

| Hafta | Konu | Kullanıldığı yer |
|---|---|---|
| 1 | Sınıf, nesne, `Main` | `Program.Main` ([Program.cs](src/NufusKayitUygulamasi/Program.cs)); tüm model sınıfları |
| 2 | Kapsülleme, doğrulamalı özellikler | `Vatandas` özellikleri (Ad, Soyad, Telefon, E-posta, tarihler) geçersiz değerde `GecersizVeriHatasi` fırlatır ([Vatandas.cs](src/NufusKutuphanesi/Modeller/Vatandas.cs)) |
| 3 | Composition, metot aşırı yükleme | `NufusMudurlugu` depolara ve kayıtlara sahiptir; `VatandasEkle(...)` ve `Ara(...)` overload'ları ([NufusMudurlugu.cs](src/NufusKutuphanesi/NufusMudurlugu.cs)); `VatandasFormu` iki yapıcısı |
| 4 | Diziler, `params`, `Array.Sort`, `Random` | `Istatistik.Ortalama/EnBuyuk/EnKucuk/Medyan`, `GruplaraAyir(int[], params int[])` ([Istatistik.cs](src/NufusKutuphanesi/Yardimcilar/Istatistik.cs)); düzensiz dizi `Ilceler[i]` ([SahteVeriKaynaklari.cs](src/NufusKutuphanesi/Veri/SahteVeriKaynaklari.cs)); `SahteVeriUretici` |
| 5 | `static`, `const`, `static readonly`, yapıcı overload'ları | `Kisi.OlusturulanNesneSayisi`, `Vatandas.ResitYasi`, `Sabitler`, `Hane` ([Hane.cs](src/NufusKutuphanesi/Modeller/Hane.cs)); `Oturum` |
| 6 | `enum`, `struct`, operatör aşırı yükleme, indeksleyici | `Cinsiyet`, `MedeniHal`, `KanGrubu`... ([Enumlar.cs](src/NufusKutuphanesi/Modeller/Enumlar.cs)); `struct TcKimlik` ve `==`/`!=` ([TcKimlik.cs](src/NufusKutuphanesi/Modeller/TcKimlik.cs)); `mudurluk["12345678901"]` |
| 7 | Sınıf kütüphanesi, isim alanları, takma isim | `NufusKutuphanesi` ayrı .dll; iki `Kayit` sınıfı (`Nufus.Islemler` ve `Nufus.Gunluk`), `using IslemKaydi = Nufus.Islemler.Kayit;` |
| 8 | String işlemleri, Regex, biçimlendirme | `MetinYardimcisi` (Türkçe büyük/küçük harf, Regex ile ad/telefon/e-posta) ([MetinYardimcisi.cs](src/NufusKutuphanesi/Yardimcilar/MetinYardimcisi.cs)); belgelerde `{etiket,-22}` hizalama |
| 9 | Kalıtım, `abstract`, `virtual/override`, arayüzler | `Kisi` → `Vatandas`/`Personel`; `Islem` → 5 işlem; `Belge` → 2 belge; `IAnahtarli`, `IDogrulanabilir`, `IYazdirilabilir`; `IVeriDeposu` → `SqlVeriDeposu` / `CsvVeriDeposu` (çok biçimlilik: `Oturum.Depo` hangisi olursa olsun aynı çağrılır) ([IVeriDeposu.cs](src/NufusKutuphanesi/Veri/IVeriDeposu.cs)); `TurkceGridMetinleri : GridLocalizer` |
| 10 | Özel istisnalar, delegate/event, generic | `Hatalar/` ([Hatalar.cs](src/NufusKutuphanesi/Hatalar/Hatalar.cs)); `Depo<T>` ve olayları ([Depo.cs](src/NufusKutuphanesi/Veri/Depo.cs)); `IslemYapildi`, `VatandasEklendi`; `TcSecici.SecimDegisti` |
| 11 | Dosya işlemleri, önişlemci | `CsvVeriDeposu` (StreamReader/Writer, `.tmp` ile güvenli yazma) ([CsvVeriDeposu.cs](src/NufusKutuphanesi/Veri/CsvVeriDeposu.cs)): CSV'ye dışa aktarma ve eski CSV verisinin içe aktarılması ([VeriAktarici.cs](src/NufusKutuphanesi/Veri/VeriAktarici.cs)); `ayarlar.json` ([Ayarlar.cs](src/NufusKayitUygulamasi/Ayarlar.cs)); `Gunlukcu`; `#if HATA_AYIKLAMA` ([Gunlukcu.cs](src/NufusKutuphanesi/Gunluk/Gunlukcu.cs), [OtomatikKontrol.cs](src/NufusKayitUygulamasi/OtomatikKontrol.cs)) |
| 12 | Windows Forms, MessageBox, DialogResult | Tüm formlar; `GirisFormu` (AcceptButton, CancelButton, gizli şifre karakteri); `Mesaj` sınıfı; `UserControl`lar |
| Ek | `.gitignore`, README, ekran görüntüsü | [.gitignore](.gitignore), bu dosya, [docs/ekran](docs/ekran) |

## Testler

```powershell
dotnet test tests\NufusKutuphanesi.Tests
```

179 xUnit testi şunları denetler:
- T.C. algoritması
- Türkçe büyük harf (`ışık` → `IŞIK`)
- Her işlemin kuralları: ölü kişiyle işlem yapılamaz, akraba evliliği engellenir, 18 yaş sınırı vb.
- Şifre özetleri: tuz, eski özetin girişte yenilenmesi, bozuk özetin reddi, dışa aktarılan CSV'de özet bulunmaması
- Bozuk CSV satırının atlanması
- SQL Server deposu: kaydet-yükle, Türkçe/özel karakterler, yalnız değişen satırların yazılması, hata olunca hiçbir şeyin yazılmaması (transaction), bozuk satırın atlanması, eksik sütunun açık hata vermesi
- CSV verisinin SQL'e aktarılması (kopuk anne/baba/eş bağlantısının boşaltılması dahil)
- Kaydet-yükle sonrası verinin aynı kalması
- Sahte verinin tutarlılığı
- İstatistik metotları
- Akıllı Arama: filtre kuralları, bozuk cevabın reddi, hata mesajları (sahte sunucuyla; internete çıkmaz)
- Belgelerde DEMO uyarısının bulunması

SQL testleri sunucuda kendi geçici veritabanlarını (`NufusTest_…`) oluşturur ve bitince siler. Sunucu `.\SQLEXPRESS` değilse
`NUFUS_TEST_SUNUCU` ortam değişkeniyle verilir.

Debug derlemesinde arayüz için bir otomatik kontrol de vardır (34 kontrol). Gerçek veriye dokunmaz; geçici bir veritabanında (`NufusKontrol`) taze veriyle çalışır ve bitince o veritabanını siler.
- Tüm formları açıp görüntülerini kaydeder ve iki belgeyi PDF'e aktarır.
- Formları doldurup gerçek düğmelere basar: giriş (hatalı/doğru/3 hata), arama, doğum, akraba evliliğinin reddi, evlilik, hanece adres değişikliği, ölüm (onay Hayır/Evet), yeni kayıt, kayıt düzeltme, CSV'ye dışa aktarma ve sunucu ayarlarındaki "Bağlantıyı Dene".
- Sunucu düşmüş gibi davranan bir depoyla kayıt hatasını dener: mesajın "Kaydedilemedi" demesi, kapanışta veri kaybı sorusu ve sunucu dönünce kaçan değişikliğin yazılması.
- Her işlemden sonra verinin veritabanına yazıldığını yeniden yükleyerek doğrular.

```powershell
src\NufusKayitUygulamasi\bin\Debug\net10.0-windows\NufusKayitUygulamasi.exe --otomatik-kontrol C:\Temp\kontrol
```

## Bilinen sınırlamalar

- Veriler SQL Server'da olsa da program aynı anda birden fazla kullanıcı için tasarlanmamıştır: iki program aynı veritabanını açarsa birbirinin değişikliğini görmez, son kaydeden kazanır.
- Yalnız Windows kimlik doğrulaması desteklenir (SQL kullanıcı adı/şifresi yoktur).
- DevExpress deneme sürümüyle derlenirse açılışta "About DevExpress" penceresi çıkar ve PDF'lerin üstünde deneme uyarısı görünür; lisanslı kurulumda çıkmaz.
- Veritabanında okunamayan (bozuk) bir satır varsa yüklenmez ve `sistem.log`'a uyarı yazılır.
- DevExpress'in Türkçe dil paketi yoktur. Tablodaki sık kullanılan metinler `TurkceGridMetinleri` ile Türkçeleştirilmiştir; bazı menü/önizleme metinleri İngilizce kalabilir.
- Sunucuya yazılamazsa işlem programda geçerli kalır ve "Kaydedilemedi" uyarısı çıkar; sunucu dönünce sonraki kayıtta yazılır. Bu sırada program kapatılırsa sorulur, yine de çıkılırsa yazılmamış işlemler kaybolur.
- Kayıt silme yalnızca hatalı açılmış kayıtlar içindir; kişiye anne/baba/eş olarak bağlı kayıt varsa silinemez.

## Git kullanımı (ek ödev föyü)

Proje klasöründe:

```powershell
git init
git add .
git commit -m "Nüfus Kayıt Sistemi: ilk sürüm"
```

`.gitignore` derleme çıktılarını (`bin/`, `obj/`), Visual Studio dosyalarını, çalışma zamanında üretilen `Veri/` klasörünü ve `ayarlar.json`'u dışarıda tutar.
