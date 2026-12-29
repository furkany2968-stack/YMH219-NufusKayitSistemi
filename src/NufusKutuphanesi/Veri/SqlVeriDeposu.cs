using System.Data;
using Microsoft.Data.SqlClient;
using Nufus.Gunluk;
using Nufus.Hatalar;
using Nufus.Modeller;
using IslemKaydi = Nufus.Islemler.Kayit;

namespace Nufus.Veri
{
    /// <summary>
    /// Verileri SQL Server'da (Vatandaslar, Personeller, IslemKayitlari tabloları) saklar.
    /// - ADO.NET ile çalışır; her değer SqlParameter ile gönderilir (SQL injection'a karşı).
    /// - Her Kaydet tek transaction'dır: bir hata olursa hiçbir değişiklik yazılmaz.
    /// - Son yüklenen/kaydedilen halin özetini tutar; sonraki Kaydet yalnızca eklenen, değişen ve silinen satırları yazar.
    /// </summary>
    public class SqlVeriDeposu : IVeriDeposu
    {
        /// <summary>Tabloları oluşturan SQL (docs/veritabani/sema.sql ile aynı).</summary>
        public const string TabloSemasi = @"IF OBJECT_ID(N'dbo.Personeller', N'U') IS NULL
CREATE TABLE dbo.Personeller (
    KullaniciAdi nvarchar(40)  NOT NULL CONSTRAINT PK_Personeller PRIMARY KEY,
    Ad           nvarchar(40)  NOT NULL,
    Soyad        nvarchar(40)  NOT NULL,
    Yetki        nvarchar(20)  NOT NULL,
    SifreOzeti   varchar(200)  NOT NULL
);

-- Önceki sürümde sütun 64 karakterdi (SHA-256); PBKDF2 özeti daha uzundur.
IF COL_LENGTH(N'dbo.Personeller', N'SifreOzeti') < 200
ALTER TABLE dbo.Personeller ALTER COLUMN SifreOzeti varchar(200) NOT NULL;

IF OBJECT_ID(N'dbo.Vatandaslar', N'U') IS NULL
CREATE TABLE dbo.Vatandaslar (
    Tc           char(11)      NOT NULL CONSTRAINT PK_Vatandaslar PRIMARY KEY,
    Ad           nvarchar(40)  NOT NULL,
    Soyad        nvarchar(40)  NOT NULL,
    Cinsiyet     nvarchar(10)  NOT NULL,
    DogumTarihi  date          NOT NULL,
    DogumYeri    nvarchar(60)  NOT NULL,
    AnneTc       char(11)      NULL CONSTRAINT FK_Vatandaslar_Anne REFERENCES dbo.Vatandaslar (Tc),
    BabaTc       char(11)      NULL CONSTRAINT FK_Vatandaslar_Baba REFERENCES dbo.Vatandaslar (Tc),
    EsTc         char(11)      NULL CONSTRAINT FK_Vatandaslar_Es   REFERENCES dbo.Vatandaslar (Tc),
    MedeniHal    nvarchar(20)  NOT NULL,
    KanGrubu     nvarchar(20)  NOT NULL,
    Meslek       nvarchar(100) NOT NULL,
    KizlikSoyadi nvarchar(40)  NULL,
    Il           nvarchar(40)  NOT NULL,
    Ilce         nvarchar(40)  NOT NULL,
    Mahalle      nvarchar(60)  NOT NULL,
    AdresDetay   nvarchar(250) NOT NULL,
    OlumTarihi   date          NULL,
    Telefon      varchar(20)   NULL,
    Eposta       nvarchar(100) NULL
);

IF OBJECT_ID(N'dbo.IslemKayitlari', N'U') IS NULL
CREATE TABLE dbo.IslemKayitlari (
    Id           int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_IslemKayitlari PRIMARY KEY,
    Tarih        datetime2(0)  NOT NULL,
    Tur          nvarchar(30)  NOT NULL,
    Tc           varchar(11)   NOT NULL,   -- bilerek foreign key değil: silinen kişinin geçmişi korunur
    Aciklama     nvarchar(1000) NOT NULL,
    Personel     nvarchar(40)  NOT NULL CONSTRAINT FK_IslemKayitlari_Personel REFERENCES dbo.Personeller (KullaniciAdi)
);";

        private static readonly string[] vatandasSutunlari =
        {
            "Tc", "Ad", "Soyad", "Cinsiyet", "DogumTarihi", "DogumYeri", "AnneTc", "BabaTc", "EsTc",
            "MedeniHal", "KanGrubu", "Meslek", "KizlikSoyadi", "Il", "Ilce", "Mahalle", "AdresDetay",
            "OlumTarihi", "Telefon", "Eposta"
        };
        private static readonly string[] personelSutunlari = { "KullaniciAdi", "Ad", "Soyad", "Yetki", "SifreOzeti" };
        private static readonly string[] islemSutunlari = { "Id", "Tarih", "Tur", "Tc", "Aciklama", "Personel" };

        // Alan dizisindeki ilişki sütunlarının yeri (KayitDonusturucu sırası).
        private const int AnneAlani = 6, BabaAlani = 7, EsAlani = 8;

        // ---------- Son yüklenen / kaydedilen halin özeti ----------
        private NufusMudurlugu? sonMudurluk;
        private Dictionary<string, string[]> vatandasOzeti = new Dictionary<string, string[]>();
        private Dictionary<string, string> personelOzeti = new Dictionary<string, string>();
        private int islemSayisi;

        public SqlVeriDeposu(string sunucu, string veritabani)
        {
            Sunucu = sunucu;
            Veritabani = veritabani;
        }

        public string Sunucu { get; }
        public string Veritabani { get; }

        /// <summary>Son Kaydet çağrısında yazılan (eklenen, güncellenen, silinen) satır sayısı.</summary>
        public int SonKayittaYazilanSatir { get; private set; }

        private string BaglantiMetni(string katalog) => new SqlConnectionStringBuilder
        {
            DataSource = Sunucu,
            InitialCatalog = katalog,
            IntegratedSecurity = true,      // Windows kimlik doğrulaması
            TrustServerCertificate = true,  // yerel sunucunun kendi imzalı sertifikası
            ConnectTimeout = 5
        }.ConnectionString;

        private SqlConnection Ac(string? katalog = null)
        {
            var c = new SqlConnection(BaglantiMetni(katalog ?? Veritabani));
            c.Open();
            return c;
        }

        private static SqlCommand Komut(SqlConnection c, SqlTransaction? tx, string sql) =>
            new SqlCommand(sql, c, tx) { CommandTimeout = 60 };

        // =================== BAĞLANTI VE ŞEMA ===================

        /// <summary>Sunucuya bağlanmayı dener; bağlanamazsa kullanıcıya gösterilecek bir VeritabaniHatasi fırlatır.</summary>
        public void BaglantiyiDene()
        {
            try
            {
                using SqlConnection c = Ac("master");
            }
            catch (SqlException ex)
            {
                throw new VeritabaniHatasi($"'{Sunucu}' sunucusuna bağlanılamadı: {ex.Message}");
            }
        }

        /// <summary>
        /// Veritabanı yoksa oluşturur (Türkçe karşılaştırma ile), eksik tabloları oluşturur.
        /// Var olan bir tabloda beklenen sütun yoksa VeritabaniHatasi fırlatır (otomatik göç yapılmaz).
        /// </summary>
        public void SemayiHazirla()
        {
            BaglantiyiDene();
            try
            {
                using (SqlConnection c = Ac("master"))
                using (SqlCommand k = Komut(c, null,
                    "IF DB_ID(@ad) IS NULL BEGIN " +
                    "DECLARE @sql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(@ad) + N' COLLATE Turkish_CI_AS'; " +
                    "EXEC (@sql); END"))
                {
                    k.Parameters.Add("@ad", SqlDbType.NVarChar, 128).Value = Veritabani;
                    k.ExecuteNonQuery();
                }

                using (SqlConnection c = Ac())
                {
                    using (SqlCommand k = Komut(c, null, TabloSemasi))
                        k.ExecuteNonQuery();
                    SutunlariDenetle(c, "Personeller", personelSutunlari);
                    SutunlariDenetle(c, "Vatandaslar", vatandasSutunlari);
                    SutunlariDenetle(c, "IslemKayitlari", islemSutunlari);
                }
            }
            catch (SqlException ex)
            {
                throw new VeritabaniHatasi($"'{Veritabani}' veritabanı hazırlanamadı: {ex.Message}");
            }
        }

        private void SutunlariDenetle(SqlConnection c, string tablo, string[] beklenen)
        {
            var olan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (SqlCommand k = Komut(c, null,
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @t"))
            {
                k.Parameters.Add("@t", SqlDbType.NVarChar, 128).Value = tablo;
                using SqlDataReader r = k.ExecuteReader();
                while (r.Read())
                    olan.Add(r.GetString(0));
            }
            string[] eksik = beklenen.Where(s => !olan.Contains(s)).ToArray();
            if (eksik.Length > 0)
                throw new VeritabaniHatasi(
                    $"'{Veritabani}' veritabanı bu sürümle uyumsuz ({tablo} tablosunda eksik sütun: {string.Join(", ", eksik)}). " +
                    $"{Veritabani} veritabanını silip programı yeniden açın.");
        }

        /// <summary>Veritabanını tamamen siler (testler ve otomatik kontrol için).</summary>
        public void VeritabaniniSil()
        {
            SqlConnection.ClearAllPools();
            using SqlConnection c = Ac("master");
            using SqlCommand k = Komut(c, null,
                "IF DB_ID(@ad) IS NOT NULL BEGIN " +
                "DECLARE @sql nvarchar(max) = N'ALTER DATABASE ' + QUOTENAME(@ad) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                "DROP DATABASE ' + QUOTENAME(@ad); EXEC (@sql); END");
            k.Parameters.Add("@ad", SqlDbType.NVarChar, 128).Value = Veritabani;
            k.ExecuteNonQuery();
        }

        public bool VeriVarMi()
        {
            try
            {
                using SqlConnection c = Ac();
                using SqlCommand k = Komut(c, null,
                    "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Personeller) OR EXISTS (SELECT 1 FROM dbo.Vatandaslar) THEN 1 ELSE 0 END");
                return Convert.ToInt32(k.ExecuteScalar()) == 1;
            }
            catch (SqlException ex)
            {
                throw new VeritabaniHatasi($"'{Veritabani}' veritabanı okunamadı: {ex.Message}");
            }
        }

        // =================== YÜKLE ===================

        public NufusMudurlugu Yukle(Gunlukcu? gunluk = null)
        {
            var m = new NufusMudurlugu();
            try
            {
                using SqlConnection c = Ac();

                using (SqlCommand k = Komut(c, null, "SELECT KullaniciAdi, Ad, Soyad, Yetki, SifreOzeti FROM dbo.Personeller ORDER BY KullaniciAdi"))
                using (SqlDataReader r = k.ExecuteReader())
                    while (r.Read())
                    {
                        string[] a = Metinler(r);
                        SatiriIsle("Personeller", a[0], gunluk, () =>
                            m.PersonelEkle(new Personel(a[0], a[1], a[2], KayitDonusturucu.EnumAl<Yetki>(a[3]), a[4])));
                    }

                using (SqlCommand k = Komut(c, null, $"SELECT {string.Join(", ", vatandasSutunlari)} FROM dbo.Vatandaslar ORDER BY Tc"))
                using (SqlDataReader r = k.ExecuteReader())
                    while (r.Read())
                    {
                        string[] a = Metinler(r);
                        SatiriIsle("Vatandaslar", a[0], gunluk, () => m.VatandasEkle(KayitDonusturucu.VatandasOlustur(a)));
                    }

                using (SqlCommand k = Komut(c, null, "SELECT Tarih, Tur, Tc, Aciklama, Personel FROM dbo.IslemKayitlari ORDER BY Id"))
                using (SqlDataReader r = k.ExecuteReader())
                    while (r.Read())
                    {
                        DateTime tarih = r.GetDateTime(0);
                        string[] a = Metinler(r);
                        SatiriIsle("IslemKayitlari", a[2], gunluk, () =>
                            m.YuklenenKaydiEkle(new IslemKaydi(tarih, KayitDonusturucu.EnumAl<IslemTuru>(a[1]), a[2], a[3], a[4])));
                    }
            }
            catch (SqlException ex)
            {
                throw new VeritabaniHatasi($"Veriler '{Veritabani}' veritabanından okunamadı: {ex.Message}");
            }

            OzetiGuncelle(m);
            gunluk?.Bilgi($"Veriler SQL Server'dan yüklendi ({Sunucu}/{Veritabani}): {m.VatandasSayisi} vatandaş, " +
                          $"{m.Personeller.Count} personel, {m.IslemKayitlari.Count} işlem kaydı.");
            return m;
        }

        /// <summary>Satırdaki değerleri metne çevirir: NULL → "", tarih → yyyy-MM-dd, boşluklar kırpılır.</summary>
        private static string[] Metinler(SqlDataReader r)
        {
            var a = new string[r.FieldCount];
            for (int i = 0; i < r.FieldCount; i++)
            {
                object deger = r.GetValue(i);
                a[i] = deger switch
                {
                    DBNull => "",
                    DateTime t => t.ToString(KayitDonusturucu.TarihBicimi, KayitDonusturucu.Degismez),
                    _ => Convert.ToString(deger, KayitDonusturucu.Degismez)!.Trim()
                };
            }
            return a;
        }

        /// <summary>Bozuk bir satır programı çökertmez: atlanır ve günlüğe uyarı yazılır (CSV deposuyla aynı kural).</summary>
        private static void SatiriIsle(string tablo, string anahtar, Gunlukcu? gunluk, Action islem)
        {
            try
            {
                islem();
            }
            catch (Exception ex) when (ex is NufusHatasi || ex is FormatException)
            {
                gunluk?.Uyari($"{tablo} tablosundaki '{anahtar}' satırı atlandı: {ex.Message}");
            }
        }

        // =================== KAYDET ===================

        public void Kaydet(NufusMudurlugu m)
        {
            // Farklı bir müdürlük nesnesi (ör. Veriyi Sıfırla) → tüm veri değiştirilir.
            bool tamamini = !ReferenceEquals(m, sonMudurluk);
            int yazilan;
            try
            {
                using SqlConnection c = Ac();
                using SqlTransaction tx = c.BeginTransaction();
                if (tamamini)
                    TumunuSil(c, tx);
                yazilan = Yaz(c, tx, m, tamamini);
                tx.Commit();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                // Transaction commit edilmediği için geri alınır; özet değişmez, sonraki Kaydet farkı yeniden yazar.
                throw new VeritabaniHatasi($"Veriler '{Veritabani}' veritabanına kaydedilemedi: {ex.Message}");
            }
            OzetiGuncelle(m);
            SonKayittaYazilanSatir = yazilan;
        }

        private static void TumunuSil(SqlConnection c, SqlTransaction tx)
        {
            using SqlCommand k = Komut(c, tx,
                "DELETE FROM dbo.IslemKayitlari; " +
                "UPDATE dbo.Vatandaslar SET AnneTc = NULL, BabaTc = NULL, EsTc = NULL; " +
                "DELETE FROM dbo.Vatandaslar; " +
                "DELETE FROM dbo.Personeller;");
            k.ExecuteNonQuery();
        }

        private int Yaz(SqlConnection c, SqlTransaction tx, NufusMudurlugu m, bool tamamini)
        {
            int yazilan = 0;
            var eskiVatandas = tamamini ? new Dictionary<string, string[]>() : vatandasOzeti;
            var eskiPersonel = tamamini ? new Dictionary<string, string>() : personelOzeti;
            int eskiIslem = tamamini ? 0 : islemSayisi;

            // 1) Personel: yeni ya da değişen satırlar (personel uygulamada silinmez).
            foreach (Personel p in m.Personeller)
            {
                string ozet = PersonelOzeti(p);
                if (eskiPersonel.TryGetValue(p.KullaniciAdi, out string? eski) && eski == ozet)
                    continue;
                using SqlCommand k = Komut(c, tx,
                    "MERGE dbo.Personeller AS h USING (SELECT @k AS KullaniciAdi) AS s ON h.KullaniciAdi = s.KullaniciAdi " +
                    "WHEN MATCHED THEN UPDATE SET Ad = @ad, Soyad = @soyad, Yetki = @yetki, SifreOzeti = @sifre " +
                    "WHEN NOT MATCHED THEN INSERT (KullaniciAdi, Ad, Soyad, Yetki, SifreOzeti) VALUES (@k, @ad, @soyad, @yetki, @sifre);");
                k.Parameters.Add("@k", SqlDbType.NVarChar, 40).Value = p.KullaniciAdi;
                k.Parameters.Add("@ad", SqlDbType.NVarChar, 40).Value = p.Ad;
                k.Parameters.Add("@soyad", SqlDbType.NVarChar, 40).Value = p.Soyad;
                k.Parameters.Add("@yetki", SqlDbType.NVarChar, 20).Value = p.Yetki.ToString();
                k.Parameters.Add("@sifre", SqlDbType.VarChar, 200).Value = p.SifreOzeti;
                k.ExecuteNonQuery();
                yazilan++;
            }

            // 2) Vatandaş farkı.
            var guncel = new Dictionary<string, string[]>();
            foreach (Vatandas v in m.Vatandaslar)
                guncel[v.Tc.Deger] = KayitDonusturucu.VatandasAlanlari(v);

            var yeniVeyaDegisen = new List<string[]>();
            foreach (KeyValuePair<string, string[]> g in guncel)
                if (!eskiVatandas.TryGetValue(g.Key, out string[]? eski) || !eski.SequenceEqual(g.Value))
                    yeniVeyaDegisen.Add(g.Value);
            List<string> silinen = eskiVatandas.Keys.Where(tc => !guncel.ContainsKey(tc)).ToList();

            // 2a) Silinenler: önce onlara işaret eden ilişkiler boşaltılır, sonra satır silinir.
            foreach (string tc in silinen)
            {
                using SqlCommand k = Komut(c, tx,
                    "UPDATE dbo.Vatandaslar SET AnneTc = NULL WHERE AnneTc = @tc; " +
                    "UPDATE dbo.Vatandaslar SET BabaTc = NULL WHERE BabaTc = @tc; " +
                    "UPDATE dbo.Vatandaslar SET EsTc = NULL WHERE EsTc = @tc; " +
                    "DELETE FROM dbo.Vatandaslar WHERE Tc = @tc;");
                k.Parameters.Add("@tc", SqlDbType.Char, 11).Value = tc;
                k.ExecuteNonQuery();
            }
            yazilan += silinen.Count;

            // 2b) Yeni ve değişenler geçici tabloya toplu kopyalanır; sonra kümeler halinde yazılır:
            //     önce ilişkisiz satırlar (birbirine eş iki yeni kişi sorun olmasın), sonra ilişki sütunları.
            if (yeniVeyaDegisen.Count > 0)
            {
                using (SqlCommand k = Komut(c, tx, "SELECT TOP (0) * INTO #Gelen FROM dbo.Vatandaslar;"))
                    k.ExecuteNonQuery();

                using (var kopya = new SqlBulkCopy(c, SqlBulkCopyOptions.Default, tx) { DestinationTableName = "#Gelen" })
                {
                    foreach (string s in vatandasSutunlari)
                        kopya.ColumnMappings.Add(s, s);
                    kopya.WriteToServer(VatandasTablosu(yeniVeyaDegisen));
                }

                string veriSutunlari = string.Join(", ", vatandasSutunlari.Where(s => s is not ("Tc" or "AnneTc" or "BabaTc" or "EsTc")).Select(s => $"h.{s} = g.{s}"));
                string ekleSutunlari = string.Join(", ", vatandasSutunlari);
                string ekleDegerleri = string.Join(", ", vatandasSutunlari.Select(s => s is "AnneTc" or "BabaTc" or "EsTc" ? "NULL" : "g." + s));
                using (SqlCommand k = Komut(c, tx,
                    $"UPDATE h SET {veriSutunlari} FROM dbo.Vatandaslar h JOIN #Gelen g ON g.Tc = h.Tc; " +
                    $"INSERT INTO dbo.Vatandaslar ({ekleSutunlari}) SELECT {ekleDegerleri} FROM #Gelen g " +
                    "WHERE NOT EXISTS (SELECT 1 FROM dbo.Vatandaslar h WHERE h.Tc = g.Tc); " +
                    "UPDATE h SET AnneTc = g.AnneTc, BabaTc = g.BabaTc, EsTc = g.EsTc FROM dbo.Vatandaslar h JOIN #Gelen g ON g.Tc = h.Tc; " +
                    "DROP TABLE #Gelen;"))
                    k.ExecuteNonQuery();
                yazilan += yeniVeyaDegisen.Count;
            }

            // 3) İşlem kayıtları yalnızca eklenir.
            for (int i = eskiIslem; i < m.IslemKayitlari.Count; i++)
            {
                IslemKaydi kayit = m.IslemKayitlari[i];
                using SqlCommand k = Komut(c, tx,
                    "INSERT INTO dbo.IslemKayitlari (Tarih, Tur, Tc, Aciklama, Personel) VALUES (@tarih, @tur, @tc, @aciklama, @personel);");
                k.Parameters.Add("@tarih", SqlDbType.DateTime2).Value = SaniyeyeKirp(kayit.Tarih);
                k.Parameters.Add("@tur", SqlDbType.NVarChar, 30).Value = kayit.Tur.ToString();
                k.Parameters.Add("@tc", SqlDbType.VarChar, 11).Value = kayit.Tc;
                k.Parameters.Add("@aciklama", SqlDbType.NVarChar, 1000).Value = kayit.Aciklama;
                k.Parameters.Add("@personel", SqlDbType.NVarChar, 40).Value = kayit.Personel;
                k.ExecuteNonQuery();
                yazilan++;
            }
            return yazilan;
        }

        /// <summary>Alan dizilerinden toplu kopyalama için DataTable kurar; boş metin → NULL, tarihler → date.</summary>
        private static DataTable VatandasTablosu(List<string[]> satirlar)
        {
            var t = new DataTable();
            foreach (string s in vatandasSutunlari)
                t.Columns.Add(s, s is "DogumTarihi" or "OlumTarihi" ? typeof(DateTime) : typeof(string));
            foreach (string[] a in satirlar)
            {
                DataRow r = t.NewRow();
                for (int i = 0; i < vatandasSutunlari.Length; i++)
                {
                    string s = vatandasSutunlari[i];
                    if (a[i].Length == 0)
                        r[i] = DBNull.Value;
                    else if (s is "DogumTarihi" or "OlumTarihi")
                        r[i] = KayitDonusturucu.TarihAl(a[i]);
                    else
                        r[i] = a[i];
                }
                t.Rows.Add(r);
            }
            return t;
        }

        private static DateTime SaniyeyeKirp(DateTime t) => new DateTime(t.Ticks - t.Ticks % TimeSpan.TicksPerSecond, t.Kind);

        private static string PersonelOzeti(Personel p) => $"{p.Ad}|{p.Soyad}|{p.Yetki}|{p.SifreOzeti}";

        private void OzetiGuncelle(NufusMudurlugu m)
        {
            var v = new Dictionary<string, string[]>();
            foreach (Vatandas x in m.Vatandaslar)
                v[x.Tc.Deger] = KayitDonusturucu.VatandasAlanlari(x);
            var p = new Dictionary<string, string>();
            foreach (Personel x in m.Personeller)
                p[x.KullaniciAdi] = PersonelOzeti(x);
            vatandasOzeti = v;
            personelOzeti = p;
            islemSayisi = m.IslemKayitlari.Count;
            sonMudurluk = m;
        }
    }
}
