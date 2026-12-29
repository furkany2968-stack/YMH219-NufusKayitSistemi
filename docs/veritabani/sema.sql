-- Nüfus Kayıt Sistemi (Demo) — veritabanı şeması
-- Sunucu: SQL Server Express (.\SQLEXPRESS), veritabanı: NufusKayitDemo
-- Program bu şemayı ilk açılışta kendisi oluşturur (SqlVeriDeposu.SemayiHazirla); bu dosya rapor ve elle kurulum içindir.

IF DB_ID(N'NufusKayitDemo') IS NULL
    CREATE DATABASE NufusKayitDemo COLLATE Turkish_CI_AS;
GO
USE NufusKayitDemo;
GO

IF OBJECT_ID(N'dbo.Personeller', N'U') IS NULL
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
);
GO
