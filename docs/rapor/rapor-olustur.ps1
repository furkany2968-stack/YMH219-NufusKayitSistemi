# YMH219 proje raporunu Word ile üretir: Nufus-Kayit-Sistemi-Rapor.docx ve .pdf
# Gerekenler: Microsoft Word. Görseller: diyagramlar\*.png (ciz.ps1) ve ekran\*.png (otomatik kontrol).
$ErrorActionPreference = 'Stop'
$kok = $PSScriptRoot
$diy = Join-Path $kok 'diyagramlar'
$ekr = Join-Path $kok 'ekran'
$cikti = Join-Path $kok 'Nufus-Kayit-Sistemi-Rapor'

# Word sabitleri
$HEAD1 = -2; $HEAD2 = -3; $HEAD3 = -4; $NORMAL = -1; $CAPTION = -35; $BULLET = -49
$ORTA = 1; $SOL = 0; $IKI_YANA = 3
$CM = 28.3465

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
$doc = $word.Documents.Add()
$sel = $word.Selection

# ---------- Sayfa ve stiller ----------
$ps = $doc.PageSetup
$ps.PaperSize = 7          # A4
$ps.TopMargin = 2.5 * $CM; $ps.BottomMargin = 2.5 * $CM
$ps.LeftMargin = 2.5 * $CM; $ps.RightMargin = 2.5 * $CM
$ps.DifferentFirstPageHeaderFooter = $true

$n = $doc.Styles.Item($NORMAL)
$n.Font.Name = 'Times New Roman'; $n.Font.Size = 12
$n.ParagraphFormat.LineSpacingRule = 1          # 1,5 satır
$n.ParagraphFormat.SpaceAfter = 6; $n.ParagraphFormat.SpaceBefore = 0
$n.ParagraphFormat.Alignment = $IKI_YANA
foreach ($h in @(@($HEAD1, 14), @($HEAD2, 13), @($HEAD3, 12))) {
    $s = $doc.Styles.Item($h[0])
    $s.Font.Name = 'Times New Roman'; $s.Font.Size = $h[1]; $s.Font.Bold = $true; $s.Font.Color = 0
    $s.Font.Italic = $false
    $s.ParagraphFormat.SpaceBefore = 12; $s.ParagraphFormat.SpaceAfter = 6
    $s.ParagraphFormat.KeepWithNext = $true; $s.ParagraphFormat.Alignment = $SOL
    $s.ParagraphFormat.LineSpacingRule = 0
}
$c = $doc.Styles.Item($CAPTION)
$c.Font.Name = 'Times New Roman'; $c.Font.Size = 10; $c.Font.Bold = $false; $c.Font.Italic = $true; $c.Font.Color = 0
$c.ParagraphFormat.Alignment = $ORTA; $c.ParagraphFormat.SpaceAfter = 12
$b = $doc.Styles.Item($BULLET)
$b.Font.Name = 'Times New Roman'; $b.Font.Size = 12
$b.ParagraphFormat.LineSpacingRule = 1; $b.ParagraphFormat.SpaceAfter = 2; $b.ParagraphFormat.Alignment = $IKI_YANA

# ---------- Yardımcılar ----------
$script:sekil = 0
$script:tablo = 0
function Stil($id) { $sel.Style = $doc.Styles.Item($id) }
function Baslik1($t) { Stil $HEAD1; $sel.TypeText($t); $sel.TypeParagraph() }
function Baslik2($t) { Stil $HEAD2; $sel.TypeText($t); $sel.TypeParagraph() }
function Baslik3($t) { Stil $HEAD3; $sel.TypeText($t); $sel.TypeParagraph() }
function P($t) { Stil $NORMAL; $sel.TypeText($t); $sel.TypeParagraph() }
function Maddeler([string[]]$liste) { foreach ($m in $liste) { Stil $BULLET; $sel.TypeText($m); $sel.TypeParagraph() } }
function SayfaSonu { $sel.InsertBreak(7) }
# Geniş diyagramlar için yatay sayfa (yeni bölüm). Sayfa numarası bölümler arasında sürer.
function YatayBasla { $sel.InsertBreak(2); $sel.PageSetup.Orientation = 1; $sel.PageSetup.DifferentFirstPageHeaderFooter = $false }
function YatayBitir { $sel.InsertBreak(2); $sel.PageSetup.Orientation = 0; $sel.PageSetup.DifferentFirstPageHeaderFooter = $false }
function Ortali($t, $boyut = 12, $kalin = $false, $sonra = 0) {
    Stil $NORMAL
    $sel.ParagraphFormat.Alignment = $ORTA
    $sel.ParagraphFormat.SpaceAfter = $sonra
    $sel.Font.Size = $boyut; $sel.Font.Bold = $kalin
    $sel.TypeText($t); $sel.TypeParagraph()
    $sel.Font.Size = 12; $sel.Font.Bold = $false
}
function BosSatir($adet = 1) { Stil $NORMAL; for ($i = 0; $i -lt $adet; $i++) { $sel.TypeParagraph() } }

function Sekil($yol, $aciklama, $genislikCm = 16, $enCokYukseklikCm = 21, $altKirpOran = 0) {
    Stil $NORMAL
    $sel.ParagraphFormat.Alignment = $ORTA
    $sel.ParagraphFormat.KeepWithNext = $true
    $sel.ParagraphFormat.LineSpacingRule = 0
    $res = $sel.InlineShapes.AddPicture($yol, $false, $true)
    $res.LockAspectRatio = -1
    if ($altKirpOran -gt 0) { $res.PictureFormat.CropBottom = $res.Height * $altKirpOran }
    $res.Width = $genislikCm * $CM
    if ($res.Height -gt $enCokYukseklikCm * $CM) { $res.Height = $enCokYukseklikCm * $CM }
    $res.Line.Visible = -1; $res.Line.ForeColor.RGB = 0xC0C0C0; $res.Line.Weight = 0.5
    $sel.TypeParagraph()
    $script:sekil++
    Stil $CAPTION
    $sel.TypeText("Şekil $($script:sekil). $aciklama")
    $sel.TypeParagraph()
}

function Tablo([string[]]$basliklar, [object[]]$satirlar, [double[]]$genislikCm, $aciklama) {
    Stil $NORMAL
    $script:tablo++
    $sel.ParagraphFormat.Alignment = $ORTA
    $sel.ParagraphFormat.KeepWithNext = $true
    $sel.Font.Italic = $true; $sel.Font.Size = 10
    $sel.TypeText("Tablo $($script:tablo). $aciklama")
    $sel.TypeParagraph()
    $sel.Font.Italic = $false; $sel.Font.Size = 12
    Stil $NORMAL
    $t = $doc.Tables.Add($sel.Range, $satirlar.Count + 1, $basliklar.Count)
    $t.Borders.Enable = $true
    $t.Range.ParagraphFormat.LineSpacingRule = 0
    $t.Range.ParagraphFormat.SpaceAfter = 0
    $t.Range.ParagraphFormat.Alignment = $SOL
    $t.Range.Font.Size = 10.5
    $t.TopPadding = 2; $t.BottomPadding = 2
    for ($k = 0; $k -lt $basliklar.Count; $k++) {
        $h = $t.Cell(1, $k + 1)
        $h.Range.Text = $basliklar[$k]; $h.Range.Font.Bold = $true
        $h.Shading.BackgroundPatternColor = 0xEEDDCC
        $t.Columns.Item($k + 1).Width = $genislikCm[$k] * $CM
    }
    $t.Rows.Item(1).HeadingFormat = -1
    for ($i = 0; $i -lt $satirlar.Count; $i++) {
        $satir = $satirlar[$i]
        for ($k = 0; $k -lt $basliklar.Count; $k++) { $t.Cell($i + 2, $k + 1).Range.Text = [string]$satir[$k] }
    }
    $sel.EndKey(6) | Out-Null
    BosSatir
}

# =====================================================================
# KAPAK
# =====================================================================
BosSatir 2
Ortali '[Üniversite logosu]' 10 $false 18
$sel.Paragraphs.Item(1).Range.Font.Color = 0x808080
Ortali 'FIRAT ÜNİVERSİTESİ' 14 $true 18
Ortali 'TEKNOLOJİ FAKÜLTESİ' 12
Ortali 'Yazılım Mühendisliği Bölümü' 12 $false 36
Ortali 'YMH219 – NESNE TABANLI PROGRAMLAMA' 13 $true
Ortali 'Dersi Proje Uygulaması ve Dokümantasyonu' 12 $false 60
Ortali 'NÜFUS KAYIT SİSTEMİ (DEMO)' 16 $true 60
Ortali 'Geliştiren' 12 $true
Ortali '……………… (Öğrenci No)   ……………… ……………… (Ad SOYAD)' 12 $false 48
Ortali 'Proje Yürütücüleri' 12 $true
Ortali 'Dr. Öğr. Üyesi V. Cem BAYDOĞAN' 12
Ortali 'Arş. Gör. Beyzanur DURMUŞ' 12 $false 48
Ortali 'ARALIK – 2026' 12 $true
SayfaSonu

# =====================================================================
# ÖNSÖZ
# =====================================================================
Ortali 'ÖNSÖZ VE TEŞEKKÜR' 14 $true 24
P 'Hayatım boyunca ve bu çalışma süresince desteklerini esirgemeyen aileme, arkadaşlarıma ve ders boyunca bilgi ve deneyimlerini paylaşan proje yürütücülerime teşekkürü bir borç bilirim. Bu projeyi gerçekleştirme aşamasında yararlandığım her kaynağı kaynaklar kısmında bildirdiğimi taahhüt ederim.'
BosSatir
Stil $NORMAL; $sel.ParagraphFormat.Alignment = 2; $sel.Font.Bold = $true
$sel.TypeText('……………… ……………… (Ad SOYAD)'); $sel.TypeParagraph(); $sel.Font.Bold = $false
SayfaSonu

# =====================================================================
# İÇİNDEKİLER
# =====================================================================
Ortali 'İÇİNDEKİLER' 14 $true 12
Stil $NORMAL
$toc = $doc.TablesOfContents.Add($sel.Range, $true, 1, 2)
$sel.EndKey(6) | Out-Null
SayfaSonu

# =====================================================================
# 1. GİRİŞ
# =====================================================================
Baslik1 '1. GİRİŞ'
Baslik2 '1.1. Projenin Tanıtılması'
P 'Nüfus Kayıt Sistemi, bir nüfus müdürlüğünde çalışan memurların vatandaş kayıtlarını tuttuğu ve nüfus olaylarını (doğum, evlilik, boşanma, ölüm ve adres değişikliği) işlediği bir masaüstü uygulamasıdır. Memur bir vatandaşı adı, soyadı ya da T.C. kimlik numarasıyla arar; kişinin kimlik, adres, aile ve hane bilgilerini tek bir kartta görür; nüfus olayını ilgili formdan kaydeder ve Nüfus Kayıt Örneği ile Aile Kayıt Örneği belgelerini yazdırabilir veya PDF olarak kaydedebilir.'
P 'Uygulama eğitim amaçlı bir demodur. Yaklaşık 600 kişilik veri program tarafından sahte olarak üretilir; T.C. kimlik numaraları gerçek algoritmaya uygun fakat rastgeledir ve gerçek bir kurumla ya da kişiyle ilgisi yoktur. Üretilen her belgenin altında "DEMO" uyarısı bulunur.'
Baslik2 '1.2. Projenin Amacı'
P 'Projenin amacı, YMH219 Nesne Tabanlı Programlama dersinin haftalık föylerinde işlenen konuları (sınıf ve nesne, kapsülleme, yapıcılar, kalıtım, soyut sınıflar, arayüzler, çok biçimlilik, generic yapılar, olaylar, özel istisnalar, dosya işlemleri ve Windows Forms) gerçek kuralları olan tek bir uygulamada bir arada kullanmaktır. Bunun yanında verileri bir veritabanı sunucusunda tutan, birim testleriyle doğrulanmış ve kullanıcıya anlaşılır hata mesajları veren bir uygulama geliştirmek hedeflenmiştir.'
Baslik2 '1.3. Projenin Kapsamı'
P 'Proje kapsamında yapılanlar:'
Maddeler @(
    'Personel girişi (nüfus memuru ve nüfus müdürü), şifrelerin tuzlu PBKDF2 özeti olarak saklanması.',
    'Vatandaş listesi, anlık arama, sıralama, gruplama ve vefat edenleri gizleme/gösterme.',
    'Vatandaş kartı: kimlik, adres, aile (anne, baba, eş, çocuklar, kardeşler), hane ve işlem geçmişi.',
    'Doğum, evlilik, boşanma, ölüm ve adres değişikliği işlemleri; her işlemin kuralları (ör. 18 yaş sınırı, yakın akraba evliliğinin engellenmesi, ölü kişiyle işlem yapılamaması).',
    'Yeni kayıt açma, kayıt düzeltme ve (yalnızca müdür için) kayıt silme.',
    'Nüfus Kayıt Örneği ve Aile Kayıt Örneği belgeleri, önizleme ve PDF çıktısı.',
    'Nüfus istatistikleri ve grafikler, işlem günlüğü ve sistem günlüğü.',
    'Verilerin SQL Server veritabanında tutulması, CSV dosyasına dışa aktarma ve eski CSV verisinin içe aktarılması.')
P 'Kapsam dışında kalanlar: gerçek bir kamu sistemine bağlantı, aynı anda birden fazla kullanıcının aynı veriyi düzenlemesi, web ve mobil arayüz.'
Baslik2 '1.4. Kullanılan Teknolojiler'
Tablo @('Teknoloji', 'Kullanıldığı yer') @(
    @('C# 14 / .NET 10', 'Tüm uygulama ve sınıf kütüphanesi'),
    @('DevExpress WinForms 26.2', 'Ribbon menü, tablo (GridControl), grafikler, formlar'),
    @('DevExpress XtraReports', 'Belgelerin önizlemesi, yazdırılması ve PDF çıktısı'),
    @('Microsoft SQL Server 2025 Express', 'Verilerin saklandığı veritabanı sunucusu'),
    @('ADO.NET (Microsoft.Data.SqlClient)', 'Veritabanı erişimi, parametreli sorgular, transaction'),
    @('xUnit', 'Birim testleri (145 test)'),
    @('Visual Studio 2026', 'Geliştirme ortamı'),
    @('Mermaid', 'UML ve ER diyagramlarının çizimi')) @(6, 10) 'Projede kullanılan teknolojiler'

# =====================================================================
# 2. PROJE PLANI
# =====================================================================
SayfaSonu
Baslik1 '2. PROJE PLANI'
Baslik2 '2.1. Sistemin Kullanıcıları'
Tablo @('Kullanıcı', 'Yapabildikleri') @(
    @('Nüfus Memuru', 'Giriş, vatandaş arama ve kartını görüntüleme, yeni kayıt, kayıt düzeltme, doğum, evlilik, boşanma, ölüm ve adres değişikliği işlemleri, belge yazdırma, istatistik ve işlem günlüğü, CSV''ye dışa aktarma, sunucu ayarları'),
    @('Nüfus Müdürü', 'Memurun yapabildiği her şeye ek olarak kayıt silme ve veriyi başlangıç durumuna sıfırlama')) @(4, 12) 'Sistemin kullanıcıları ve yetkileri'
P 'Demo hesaplar: memur / Memur2026! ve mudur / Mudur2026!. Üç kez hatalı şifre girilirse program kapanır.'

Baslik2 '2.2. GANT İş Akış Diyagramı'
P 'Projenin geliştirme aşamaları aşağıda sırasıyla verilmiştir. Başlangıç ve bitiş tarihleri geliştirici tarafından doldurulacaktır.'
Tablo @('No', 'Aşama', 'Yapılan işler', 'Başlangıç', 'Bitiş') @(
    @('1', 'Analiz', 'Föy konularının belirlenmesi, nüfus işlemlerinin kurallarının çıkarılması', '…/…/2026', '…/…/2026'),
    @('2', 'Tasarım', 'Sınıf yapısı, UML diyagramları, ekran tasarımları', '…/…/2026', '…/…/2026'),
    @('3', 'Sınıf kütüphanesi', 'Modeller, işlemler ve kuralları, sahte veri üretici, belgeler', '…/…/2026', '…/…/2026'),
    @('4', 'Birim testleri', 'T.C. algoritması, işlem kuralları, kaydet-yükle, istatistik testleri', '…/…/2026', '…/…/2026'),
    @('5', 'Kullanıcı arayüzü', 'Giriş, ana pencere (Ribbon), vatandaş kartı ve işlem formları', '…/…/2026', '…/…/2026'),
    @('6', 'Belgeler ve raporlar', 'Nüfus / Aile Kayıt Örneği, PDF çıktısı, istatistik grafikleri', '…/…/2026', '…/…/2026'),
    @('7', 'Veritabanına geçiş', 'SQL Server şeması, veri deposu, CSV aktarımı, sunucu ayarları', '…/…/2026', '…/…/2026'),
    @('8', 'Test ve düzeltme', 'Otomatik arayüz kontrolü, kod gözden geçirme, hata düzeltmeleri', '…/…/2026', '…/…/2026'),
    @('9', 'Dokümantasyon', 'README, ER diyagramı, proje raporu', '…/…/2026', '…/…/2026')) @(1, 3.2, 7.2, 2.3, 2.3) 'Proje aşamaları (GANT iş akışı)'

Baslik2 '2.3. İşlevsel İhtiyaçlar (Olmazsa Olmazlar)'
Maddeler @(
    'F1. Personel kullanıcı adı ve şifreyle giriş yapabilmeli; hatalı girişler sınırlanmalı.',
    'F2. Vatandaşlar listelenmeli; ad, soyad veya T.C. kimlik numarasıyla aranabilmeli.',
    'F3. Bir vatandaşın kimlik, adres, aile, hane ve işlem geçmişi görüntülenebilmeli.',
    'F4. Yeni vatandaş kaydı açılabilmeli, kayıt bilgileri düzeltilebilmeli.',
    'F5. Doğum bildiriminde bebeğe geçerli ve benzersiz bir T.C. kimlik numarası verilmeli; soyadı babadan (yoksa anneden), adresi anneden alınmalı.',
    'F6. Evlilikte iki tarafın 18 yaşını doldurmuş, sağ, bekâr ve farklı cinsiyette olması, yakın akraba olmaması denetlenmeli; kadın eşinin soyadını almalı.',
    'F7. Boşanmada iki taraf "Boşanmış" olmalı, kadın önceki soyadına dönmeli.',
    'F8. Ölüm bildiriminde kişi vefat etmiş olarak işaretlenmeli, yaşayan eşin medeni hali "Dul" olmalı.',
    'F9. Adres değişikliği yapılabilmeli; istenirse hanedeki herkes birlikte taşınmalı.',
    'F10. Nüfus Kayıt Örneği ve Aile Kayıt Örneği belgeleri üretilmeli, yazdırılabilmeli ve PDF olarak kaydedilebilmeli.',
    'F11. Yapılan her işlem, tarihi ve yapan personelle birlikte kaydedilmeli.',
    'F12. Veriler kalıcı olarak saklanmalı; program kapatılıp açıldığında kaldığı yerden devam etmeli.')

Baslik2 '2.4. İşlevsel Olmayan İhtiyaçlar (İlave Özellikler)'
Maddeler @(
    'Güvenlik: şifreler açık metin olarak değil tuzlu PBKDF2 özeti olarak saklanır; veritabanı sorgularının hepsi parametrelidir (SQL enjeksiyonuna karşı).',
    'Veri bütünlüğü: her kaydetme tek bir transaction içinde yapılır; hata olursa hiçbir değişiklik yazılmaz. Anne, baba ve eş bağlantıları veritabanında foreign key ile korunur.',
    'Performans: kaydetmede yalnızca değişen satırlar yazılır; yaklaşık 600 kişilik listede arama anında sonuç verir.',
    'Kullanılabilirlik: Türkçe arayüz, Ribbon menü, sütuna göre sıralama ve gruplama, anlaşılır hata ve onay mesajları.',
    'Hata durumları: sunucuya bağlanılamazsa Sunucu Ayarları penceresi açılır; kayıt yapılamazsa işlem kaybolmaz, sunucu düzelince bir sonraki kayıtta yazılır; kaydedilmemiş veri varken çıkışta kullanıcı uyarılır.',
    'Test edilebilirlik: iş kuralları arayüzden bağımsız bir sınıf kütüphanesindedir; 145 birim testi ve 32 adımlık otomatik arayüz kontrolü vardır.',
    'İzlenebilirlik: tüm işlemler işlem günlüğüne, sistem olayları sistem.log dosyasına yazılır.',
    'Yapılandırma: sunucu ve veritabanı adı ayarlar.json dosyasından okunur ve program içinden değiştirilebilir.')

Baslik2 '2.5. UML Diyagramları'
Baslik3 '2.5.1. Use-Case (Kullanım Durumu) Diyagramı'
P 'Sistemin iki aktörü vardır. Nüfus müdürü, nüfus memurunun bütün kullanım durumlarını devralır (genelleme) ve bunlara ek olarak kayıt silme ve veriyi sıfırlama işlemlerini yapabilir.'
Sekil (Join-Path $diy '1-use-case.png') 'Use-Case diyagramı' 11 17
YatayBasla
Baslik3 '2.5.2. Class (Sınıf) Diyagramı'
P 'Kisi soyut sınıfından Vatandas ve Personel türer. Islem soyut sınıfının Dogrula, Uygula ve Aciklama metotlarını beş nüfus işlemi kendine göre yeniden tanımlar (çok biçimlilik). NufusMudurlugu merkezi sınıftır: vatandaş ve personel depolarını (generic Depo<T>) ve işlem kayıtlarını içerir, işlemleri uygular ve IslemYapildi olayını tetikler. Veriler IVeriDeposu arayüzü üzerinden saklanır; bu arayüzü SqlVeriDeposu ve CsvVeriDeposu sınıfları uygular. Belge soyut sınıfından iki belge türer.'
Sekil (Join-Path $diy '2-class.png') 'Class diyagramı (temel sınıflar)' 24.5 10
YatayBitir
Baslik3 '2.5.3. Activity (Etkinlik) Diyagramı'
P 'Aşağıdaki diyagram, memurun sisteme girişinden doğum bildiriminin veritabanına kaydedilmesine kadar olan akışı gösterir. Kurallara uymayan bir girişte işlem yapılmaz ve kullanıcı uyarılır; veritabanına yazılamazsa işlem programda geçerli kalır ve bir sonraki kayıtta yeniden denenir.'
Sekil (Join-Path $diy '3-activity.png') 'Activity diyagramı: doğum bildirimi' 9 19
YatayBasla
Baslik3 '2.5.4. Sequence (Sıralama) Diyagramı'
P 'Doğum bildiriminde nesneler arasındaki mesajlaşma: form, işlemi NufusMudurlugu nesnesine verir; işlem önce doğrulanır, sonra uygulanır. İşlem bitince tetiklenen IslemYapildi olayıyla ana pencere değişiklikleri SqlVeriDeposu üzerinden tek bir transaction içinde veritabanına yazar.'
Sekil (Join-Path $diy '4-sequence.png') 'Sequence diyagramı: doğum bildirimi' 24.5 12
YatayBitir
Baslik3 '2.5.5. Interaction (Etkileşime Genel Bakış) Diyagramı'
P 'Etkileşime genel bakış diyagramı, programın bir oturum boyunca hangi etkileşimlerden geçtiğini gösterir. "ref" kutuları ayrıntısı başka bir diyagramda olan etkileşimleri, "sd" kutuları ise sıralama diyagramlarını temsil eder (doğum bildiriminin ayrıntısı Şekil 4''tedir).'
Sekil (Join-Path $diy '5-interaction.png') 'Interaction Overview diyagramı' 11 21

# =====================================================================
# 3. PROJE GERÇEKLEŞTİRİLMESİ
# =====================================================================
SayfaSonu
Baslik1 '3. PROJE GERÇEKLEŞTİRİLMESİ'
Baslik2 '3.1. Modüllerin ve Tüm Formların Tasarımı'
P 'Çözüm üç projeden oluşur. İş kuralları arayüzden ayrı bir sınıf kütüphanesindedir; böylece kurallar arayüz olmadan test edilebilir.'
Tablo @('Modül', 'İçerik') @(
    @('NufusKutuphanesi (sınıf kütüphanesi)', 'Modeller (Kisi, Vatandas, Personel, Adres, TcKimlik), İşlemler (Doğum, Evlilik, Boşanma, Ölüm, Adres Değişikliği), Veri (IVeriDeposu, SqlVeriDeposu, CsvVeriDeposu, SahteVeriUretici), Belgeler, Günlük, Hatalar, Yardımcılar'),
    @('NufusKayitUygulamasi (WinForms)', 'Formlar, kullanıcı kontrolleri (TcSecici, AdresGirisi), belge raporu (XtraReport), oturum ve ayarlar'),
    @('NufusKutuphanesi.Tests (xUnit)', '145 birim testi; SQL testleri kendi geçici veritabanında çalışır')) @(5.5, 10.5) 'Projenin modülleri'

Baslik3 'Giriş Formu'
P 'Program açıldığında personel kullanıcı adı ve şifresiyle giriş yapar. Şifre gizli karakterlerle yazılır; üç hatalı denemede program kapanır. Alt kısımda bağlanılan sunucu görünür; "Sunucu Ayarları" düğmesiyle sunucu değiştirilebilir.'
Sekil (Join-Path $ekr '01-giris.png') 'Giriş formu' 8
Baslik3 'Sunucu Ayarları Formu'
P 'Sunucuya bağlanılamadığında hata mesajıyla birlikte kendiliğinden açılır; giriş ekranından da açılabilir. "Bağlantıyı Dene" ayarı kaydetmeden sunucuyu dener. Veritabanı yoksa program onu ve tablolarını kendisi oluşturur. Şekildeki kırmızı yazı, bağlantı kurulamadığında gösterilen mesajın bir örneğidir.'
Sekil (Join-Path $ekr '15-sunucu-ayarlari.png') 'Sunucu Ayarları formu' 9
Baslik3 'Ana Pencere'
P 'Ribbon menüde dört sayfa vardır: Vatandaş (yeni kayıt, kartı aç, düzenle, sil, vefat edenleri göster), İşlemler (doğum, evlilik, boşanma, ölüm, adres değişikliği), Raporlar (belgeler, istatistikler, işlem günlüğü) ve Sistem (CSV''ye dışa aktar, veriyi sıfırla, çıkış). Tabloda ad, soyad veya T.C. ile anlık arama yapılır; sütun başlığı sürüklenerek gruplama yapılabilir. Durum çubuğunda kayıtlı ve yaşayan kişi sayısı, oturum açan personel, son işlem ve bağlanılan sunucu görünür. Boşanma işlemi ayrı bir form açmaz: kişinin T.C. numarası sorulur, eşi bulunur ve onay alınarak kaydedilir.'
Sekil (Join-Path $ekr '02-ana-form.png') 'Ana pencere' 15
Baslik3 'Vatandaş Kartı'
P 'Seçilen kişinin bilgileri sekmelerde gösterilir: Kimlik, Adres, Aile (eş, çocuklar, anne, baba ve kardeşler, yakınlık derecesiyle), Hane (aynı adreste oturanlar) ve İşlem Geçmişi. Aile listesinde bir kişiye çift tıklanınca onun kartı açılır. Alttaki düğmelerle belgeler üretilir ve kayıt düzenlenir.'
Sekil (Join-Path $ekr '03-vatandas-karti-aile.png') 'Vatandaş kartı, aile sekmesi' 12
Baslik3 'Yeni Kayıt ve Kayıt Düzeltme Formu'
P 'Aynı form iki amaçla kullanılır. Yeni kayıtta kişiye yeni bir T.C. kimlik numarası verilir; düzeltmede mevcut kaydın bilgileri değiştirilir. Ad ve soyad yalnızca harflerden oluşmalı, telefon 05XXXXXXXXX biçiminde, e-posta geçerli olmalıdır; adres il, ilçe, mahalle ve ayrıntı olarak girilir.'
Sekil (Join-Path $ekr '04-yeni-kayit.png') 'Yeni kayıt formu' 8.5
Sekil (Join-Path $ekr '05-duzenle.png') 'Kayıt düzeltme formu' 8.5
Baslik3 'Doğum Bildirimi Formu'
P 'Anne ve baba T.C. numarasıyla bulunur ve adlarının altında kısa bilgileri gösterilir. Bebeğin adı, cinsiyeti, doğum tarihi ve doğum yeri girilir. Kaydedilince bebeğe yeni ve benzersiz bir T.C. numarası verilir; soyadı babadan (baba yoksa anneden), adresi anneden alınır.'
Sekil (Join-Path $ekr '06-dogum.png') 'Doğum bildirimi formu' 9.5
Baslik3 'Evlilik Kaydı Formu'
P 'Evlenecek iki kişi T.C. numarasıyla seçilir ve evlilik tarihi girilir. Tarafların 18 yaşını doldurmuş, sağ ve bekâr olması, farklı cinsiyette olması ve yakın akraba olmaması denetlenir; kural bozulursa kayıt yapılmaz ve nedeni gösterilir.'
Sekil (Join-Path $ekr '07-evlilik.png') 'Evlilik kaydı formu' 9.5
Baslik3 'Ölüm Bildirimi Formu'
P 'Vefat eden kişi ve ölüm tarihi girilir. Kayıt onay alındıktan sonra yapılır; kişi evliyse yaşayan eşinin medeni hali "Dul" olur.'
Sekil (Join-Path $ekr '08-olum.png') 'Ölüm bildirimi formu' 9.5
Baslik3 'Adres Değişikliği Formu'
P 'Kişinin yeni adresi il, ilçe, mahalle ve ayrıntı olarak girilir; il seçilince ilçe listesi dolar. "Hanedeki diğer kişileri de taşı" seçiliyse aynı adreste oturan herkesin adresi birlikte değişir.'
Sekil (Join-Path $ekr '09-adres.png') 'Adres değişikliği formu' 9.5
Baslik3 'Kişi Seç Formu'
P 'Aramada birden fazla kişi bulunduğunda açılır; kullanıcı listeden doğru kişiyi seçer.'
Sekil (Join-Path $ekr '10-kisi-sec.png') 'Kişi seç formu' 9.5
Baslik3 'İstatistikler Formu'
P 'Toplam, yaşayan ve vefat eden kişi sayıları, ortalama ve ortanca (medyan) yaş gibi özet bilgiler ile cinsiyet, yaş grubu ve il dağılımı grafikleri gösterilir.'
Sekil (Join-Path $ekr '11-istatistik.png') 'İstatistikler formu' 14
Baslik3 'İşlem Günlüğü Formu'
P 'İlk sekmede yapılan bütün nüfus işlemleri tarihi, türü, ilgili kişi ve işlemi yapan personelle listelenir. İkinci sekmede sistem günlüğü (sistem.log) görüntülenir.'
Sekil (Join-Path $ekr '12-islem-gunlugu.png') 'İşlem günlüğü formu' 14

Baslik2 '3.2. Veritabanı Tasarımı (ER Diyagramı)'
P 'Veriler SQL Server Express üzerindeki NufusKayitDemo veritabanında, Türkçe harmanlamayla (Turkish_CI_AS) tutulur. Program ilk açılışta veritabanını ve tabloları kendisi oluşturur; aynı tabloları oluşturan betik projede docs/veritabani/sema.sql dosyasındadır.'
Sekil (Join-Path $diy '6-er.png') 'ER diyagramı' 12 20
Tablo @('Tablo', 'Anahtar', 'Açıklama') @(
    @('Vatandaslar', 'Tc', 'Kişi ve adres bilgileri. AnneTc, BabaTc ve EsTc aynı tablodaki başka bir kişiyi gösterir (öz-ilişki, foreign key).'),
    @('Personeller', 'KullaniciAdi', 'Sisteme giriş yapan personel; şifre tuzlu PBKDF2 özeti olarak saklanır.'),
    @('IslemKayitlari', 'Id (otomatik artan)', 'Yapılan her nüfus işlemi. Personel sütunu foreign key''dir; Tc sütunu bilerek foreign key yapılmamıştır, böylece silinen kişinin işlem geçmişi korunur.')) @(3.3, 3.2, 9.5) 'Veritabanı tabloları'
P 'Veritabanına erişim ADO.NET ile yapılır ve bütün sorgular parametrelidir. Her kaydetme tek bir transaction''dır. Kaydetmede yalnızca son yüklemeden bu yana değişen satırlar yazılır; çok satırlı yazmalarda SqlBulkCopy ile geçici bir tabloya aktarılan veri tek seferde güncellenir. Anne, baba ve eş bağlantıları foreign key olduğundan yeni kayıtlar önce bağlantısız eklenir, bağlantılar ardından yazılır.'

Baslik2 '3.3. Çıktılar ve Raporlar'
P 'Vatandaş kartından ya da Raporlar menüsünden iki belge üretilir: Nüfus Kayıt Örneği (kişinin kimlik, aile ve adres bilgileri) ve Aile Kayıt Örneği (kişinin eşi ve çocuklarıyla birlikte aile bilgileri). Belgeler DevExpress XtraReports önizlemesinde açılır; buradan yazdırılabilir veya PDF olarak kaydedilebilir. Her belgenin altında "DEMO" uyarısı bulunur.'
Sekil (Join-Path $ekr '13-nufus-kayit-ornegi.png') 'Nüfus Kayıt Örneği, PDF çıktısının ilk sayfası' 14 20 0.5
P 'Not: Şekildeki üst kısımda görünen kırmızı İngilizce yazı, DevExpress''in deneme sürümünün çıktılara eklediği uyarıdır; lisanslı kurulumda görünmez.'
P 'Diğer çıktılar:'
Maddeler @(
    'İstatistikler: özet sayılar ve grafikler (Şekil 17).',
    'CSV''ye Dışa Aktar: tüm veri seçilen klasöre vatandaslar.csv, personel.csv ve islemler.csv dosyaları olarak yazılır; şifre özetleri bu dosyalara yazılmaz.',
    'İşlem günlüğü ve sistem.log: yapılan işlemlerin ve sistem olaylarının kaydı.')

# =====================================================================
# 4. EKSİKLİKLER
# =====================================================================
SayfaSonu
Baslik1 '4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER'
Baslik2 '4.1. Proje Planında Yapılması Planlanmış Ancak Eksik Kalan Modüller'
Maddeler @(
    'Kurulum (setup .exe) dosyası hazırlanmamıştır; program kaynak koddan derlenerek çalıştırılır (bkz. Bölüm 5).',
    'Program aynı anda birden fazla kullanıcı için tasarlanmamıştır: iki program aynı veritabanını açarsa birbirinin değişikliğini görmez, son kaydeden kazanır.',
    'Veritabanına yalnızca Windows kimlik doğrulamasıyla bağlanılabilir; SQL kullanıcı adı ve şifresiyle bağlantı desteklenmez.',
    'DevExpress''in Türkçe dil paketi olmadığı için bazı menü ve önizleme metinleri İngilizce kalabilir.',
    'Sunucu yeniden açıldıktan sonra ilk birkaç saniye bağlantı hatası sürebilir; "Bağlantıyı Dene" düğmesi beklerken pencere kısa süre donar.')
Baslik2 '4.2. Projeye Eklenmesi İçeriği Zenginleştirecek Modüller'
Maddeler @(
    'Çok kullanıcılı çalışma: kayıt kilitleme ve eşzamanlı değişikliklerin algılanması.',
    'Rol bazlı ayrıntılı yetkilendirme ve personel yönetimi ekranı.',
    'Veritabanı yedekleme ve geri yükleme ekranı.',
    'Kimlik kartı başvurusu, randevu ve vatandaşlık işlemleri gibi ek nüfus hizmetleri.',
    'İstatistiklerin ve listelerin Excel/PDF raporu olarak dışa aktarılması.',
    'Web veya mobil arayüz ile vatandaşın kendi kaydını sorgulayabilmesi.')

# =====================================================================
# 5. PROJE TESLİM
# =====================================================================
Baslik1 '5. PROJE TESLİM'
P 'Proje kaynak kodlarıyla birlikte teslim edilmektedir. Kurulum (setup .exe) dosyası hazırlanmamıştır; program aşağıdaki adımlarla kaynak koddan derlenip çalıştırılır.'
Baslik3 'Adım 1: Gerekli yazılımların kurulması'
Maddeler @(
    '.NET 10 SDK ve Visual Studio 2026 (veya dotnet komut satırı).',
    'DevExpress 26.2 (WinForms ve Reporting). Kurulumla gelen yerel NuGet klasörü projedeki nuget.config dosyasında tanımlıdır.',
    'SQL Server 2025 Express: Microsoft''un sitesinden indirilir ve "Basic" kurulum seçilir; örnek adı SQLEXPRESS olarak kalır. Windows kullanıcısı sunucuda yetkili olur, ayrıca kullanıcı veya şifre gerekmez.')
Stil $NORMAL; $sel.ParagraphFormat.Alignment = $SOL; $sel.TypeText('Not: NVMe diskli bazı bilgisayarlarda SQL Server kurulumu "Wait on the Database Engine recovery handle failed" hatasıyla durabilir. Bu, diskin sektör boyutundan kaynaklanan bilinen bir sorundur; Microsoft''un ilgili sorun giderme makalesindeki ForcedPhysicalSectorSizeInBytes kayıt defteri ayarı yapılıp bilgisayar yeniden başlatıldıktan sonra kurulum tekrarlanır.'); $sel.TypeParagraph()
Baslik3 'Adım 2: Projenin derlenmesi'
P 'NufusKayitSistemi.sln Visual Studio ile açılır, NufusKayitUygulamasi başlangıç projesi yapılır ve F5 ile çalıştırılır. Komut satırından da aşağıdaki komutlarla derlenip test edilebilir:'
Stil $NORMAL; $sel.Font.Name = 'Consolas'; $sel.Font.Size = 10; $sel.ParagraphFormat.Alignment = $SOL; $sel.ParagraphFormat.LineSpacingRule = 0
$sel.TypeText("dotnet build NufusKayitSistemi.sln"); $sel.TypeParagraph()
$sel.TypeText("dotnet test tests\NufusKutuphanesi.Tests"); $sel.TypeParagraph()
$sel.TypeText("dotnet run --project src\NufusKayitUygulamasi"); $sel.TypeParagraph()
$sel.Font.Name = 'Times New Roman'; $sel.Font.Size = 12
Baslik3 'Adım 3: İlk açılış'
P 'Program ilk açılışta .\SQLEXPRESS sunucusuna bağlanır, NufusKayitDemo veritabanını ve tablolarını oluşturur ve yaklaşık 600 kişilik sahte veriyi üretir. Sunucuya bağlanılamazsa Sunucu Ayarları penceresi açılır (Şekil 7); doğru sunucu adı girilip "Bağlantıyı Dene" ile denendikten sonra Kaydet''e basılır. Ayar, programın yanındaki ayarlar.json dosyasına yazılır.'
Baslik3 'Adım 4: Giriş'
P 'Giriş ekranında (Şekil 6) demo hesaplardan biriyle (memur / Memur2026! veya mudur / Mudur2026!) giriş yapılır ve ana pencere açılır (Şekil 8).'

# =====================================================================
# 6. SONUÇ
# =====================================================================
Baslik1 '6. SONUÇ'
Baslik2 'Projenin Genel Değerlendirmesi'
P 'Artıları: Uygulama sahte veriyle de olsa gerçek kuralları olan, uçtan uca çalışan bir sistemdir. İş kuralları arayüzden ayrı bir sınıf kütüphanesinde tutulduğu için kolayca test edilebilmiş; 145 birim testi ve otomatik arayüz kontrolüyle doğrulanmıştır. Veriler SQL Server''da transaction ve foreign key korumasıyla saklanır; sunucu hatalarında veri kaybı önlenir ve kullanıcı anlaşılır mesajlarla bilgilendirilir.'
P 'Eksileri: Program tek kullanıcı için tasarlanmıştır, kurulum dosyası yoktur ve DevExpress''in deneme sürümü kullanıldığı için çıktılarda deneme uyarısı görünür. Eksiklerin tamamı Bölüm 4''te listelenmiştir.'
P 'Tercih edilme sebebi: Nüfus işlemleri; kalıtım (kişi, vatandaş, personel), çok biçimlilik (farklı kuralları olan işlemler), olaylar ve özel istisnalar gibi dersin konularını doğal olarak gerektirir. Aile ilişkileri, hane ve akrabalık kuralları da hem sınıf tasarımı hem de veritabanı tasarımı için zengin bir örnek sunar.'
Baslik2 'Projenin Geliştirme Süresi Boyunca Katkısı'
P 'Bu proje sayesinde nesne tabanlı programlamanın temel kavramlarını tek tek örneklerin ötesinde, birbiriyle ilişkili sınıflardan oluşan bir uygulamada kullanma fırsatı buldum. İş kurallarını arayüzden ayırmanın test yazmayı nasıl kolaylaştırdığını, veritabanında transaction ve foreign key kullanmanın veri bütünlüğünü nasıl koruduğunu ve kullanıcıya anlaşılır hata mesajı vermenin önemini uygulamalı olarak öğrendim.'
P 'Geliştirme sürecinde kod yazımı, test ve hata ayıklama aşamalarında yapay zekâ destekli kodlama aracı Claude Code''dan yararlandım; aracın önerdiği kodları çalıştırıp testlerle doğrulayarak projeye aldım.'

# =====================================================================
# 7. KAYNAKLAR
# =====================================================================
Baslik1 '7. KAYNAKLAR'
$kaynaklar = @(
    'YMH219 Nesne Tabanlı Programlama dersi haftalık föyleri (Hafta 1–12 ve ek föy), Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü.',
    'Microsoft Learn, C# belgeleri: https://learn.microsoft.com/dotnet/csharp/',
    'Microsoft Learn, Windows Forms belgeleri: https://learn.microsoft.com/dotnet/desktop/winforms/',
    'Microsoft Learn, Microsoft.Data.SqlClient ile ADO.NET: https://learn.microsoft.com/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace',
    'Microsoft, SQL Server indirmeleri (Express sürümü): https://www.microsoft.com/sql-server/sql-server-downloads',
    'Microsoft Learn, "Troubleshoot errors related to system disk sector size greater than 4 KB": https://learn.microsoft.com/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size',
    'DevExpress WinForms belgeleri: https://docs.devexpress.com/WindowsForms/',
    'DevExpress Reporting belgeleri: https://docs.devexpress.com/XtraReports/',
    'xUnit.net belgeleri: https://xunit.net/',
    'Mermaid diyagram aracı: https://mermaid.js.org/',
    'Vikipedi, "T.C. Kimlik Numarası" (doğrulama algoritması): https://tr.wikipedia.org/wiki/T.C._Kimlik_Numarası',
    'Anthropic, Claude Code (yapay zekâ destekli kodlama aracı): https://claude.com/claude-code')
for ($i = 0; $i -lt $kaynaklar.Count; $i++) {
    Stil $NORMAL; $sel.ParagraphFormat.Alignment = $SOL; $sel.ParagraphFormat.LineSpacingRule = 0; $sel.ParagraphFormat.SpaceAfter = 4
    $sel.ParagraphFormat.LeftIndent = 0.9 * $CM; $sel.ParagraphFormat.FirstLineIndent = -0.9 * $CM
    $sel.TypeText("[$($i + 1)]`t" + $kaynaklar[$i]); $sel.TypeParagraph()
}
$sel.ParagraphFormat.LeftIndent = 0; $sel.ParagraphFormat.FirstLineIndent = 0

# ---------- Sayfa numarası (kapak hariç) ----------
$footer = $doc.Sections.Item(1).Footers.Item(1)
$footer.PageNumbers.Add(1, $false) | Out-Null

$toc.Update()
# Depo herkese açık: Word, yazar adını dosya bilgilerine yazmasın.
$doc.RemovePersonalInformation = $true
$doc.SaveAs2("$cikti.docx", 16)
$doc.ExportAsFixedFormat("$cikti.pdf", 17)
"Şekil: $($script:sekil), Tablo: $($script:tablo), Sayfa: " + $doc.ComputeStatistics(2)
$doc.Close(0)
$word.Quit()
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($word) | Out-Null
