-- İnsan Kaynakları Yönetim Sistemi: veritabanı kurulumu
--
-- Veritabanını Türkçe harmanlamayla oluşturur, tabloları kurar ve uydurma örnek veriyle doldurur.
-- Örnekteki kişiler, TC numaraları (0 ile başlar, geçerli olamaz), e-postalar ve telefonlar gerçek değildir.
-- İzin, maaş ve vardiya kayıtları betiğin çalıştığı güne göre üretilir; özet ekranı her zaman dolu görünür.
--
-- Kullanıcı tablosu boş kurulur. Uygulama ilk açılışta yönetici hesabını oluşturmanı ister;
-- parolalar düz metin değil, PBKDF2 özeti olarak saklanır.
--
-- Çalıştırma: SQL Server Management Studio'da açıp çalıştırın ya da
--   sqlcmd -S . -E -f 65001 -i veritabani\kurulum.sql

-- Veritabanı zaten varsa içindeki veriyi ezmemek için hiçbir şey yapmadan duruyorum
IF DB_ID(N'İnsanKaynaklarıYönetimi') IS NOT NULL
BEGIN
    RAISERROR(N'İnsanKaynaklarıYönetimi veritabanı zaten var; kurulum yapılmadı.', 16, 1);
    SET NOEXEC ON;
END
GO

CREATE DATABASE [İnsanKaynaklarıYönetimi] COLLATE Turkish_CI_AS;
GO

USE [İnsanKaynaklarıYönetimi];
GO

-- 1. KULLANICILAR (giriş hesapları)
CREATE TABLE [Kullanicilar] (
    [KullaniciId]  INT IDENTITY(1,1) PRIMARY KEY,
    [KullaniciAdi] VARCHAR(50)  NOT NULL UNIQUE,
    [SifreHash]    VARCHAR(200) NOT NULL,
    [Rol]          VARCHAR(20)  NOT NULL DEFAULT 'Admin'
);
GO

-- 2. PERSONEL
CREATE TABLE [personel] (
    [PersonelId]  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ad]          VARCHAR(50)  NULL,
    [Soyad]       VARCHAR(50)  NULL,
    [TcNo]        VARCHAR(11)  NULL,
    [DogumTarihi] DATE         NULL,
    [Eposta]      VARCHAR(100) NULL,
    [Telefon]     VARCHAR(15)  NULL
);
GO

SET IDENTITY_INSERT [personel] ON;
INSERT INTO [personel] ([PersonelId], [Ad], [Soyad], [TcNo], [DogumTarihi], [Eposta], [Telefon]) VALUES
 (1011, 'Deniz',  'Aksoy',    '00000000011', '1994-03-12', 'deniz.aksoy@ornek.com',    '05000000011'),
 (1021, 'Emre',   'Kaplan',   '00000000021', '1991-07-08', 'emre.kaplan@ornek.com',    '05000000021'),
 (1031, 'Selin',  'Ateş',     '00000000031', '1988-11-23', 'selin.ates@ornek.com',     '05000000031'),
 (1041, 'Burak',  'Güneş',    '00000000041', '1985-02-17', 'burak.gunes@ornek.com',    '05000000041'),
 (1051, 'Ece',    'Toprak',   '00000000051', '1997-05-30', 'ece.toprak@ornek.com',     '05000000051'),
 (1061, 'Kaan',   'Yalçın',   '00000000061', '1993-09-04', 'kaan.yalcin@ornek.com',    '05000000061'),
 (1071, 'Merve',  'Uçar',     '00000000071', '1999-12-19', 'merve.ucar@ornek.com',     '05000000071'),
 (1081, 'Onur',   'Bulut',    '00000000081', '1990-06-26', 'onur.bulut@ornek.com',     '05000000081'),
 (1091, 'Gizem',  'Kara',     '00000000091', '1996-01-14', 'gizem.kara@ornek.com',     '05000000091'),
 (2011, 'Tolga',  'Demirtaş', '00000000101', '1987-08-02', 'tolga.demirtas@ornek.com', '05000000101'),
 (2021, 'Aslı',   'Çınar',    '00000000111', '1995-04-09', 'asli.cinar@ornek.com',     '05000000111'),
 (2031, 'Serkan', 'Erdem',    '00000000121', '1992-10-27', 'serkan.erdem@ornek.com',   '05000000121');
SET IDENTITY_INSERT [personel] OFF;
GO

-- 3. KADRO (birim ve unvanlar)
CREATE TABLE [kadro] (
    [KadroId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [BirimAd] VARCHAR(100) NULL,
    [UnvanAd] VARCHAR(100) NULL
);
GO

SET IDENTITY_INSERT [kadro] ON;
INSERT INTO [kadro] ([KadroId], [BirimAd], [UnvanAd]) VALUES
 (1010, 'Satış', 'Temsilci'),
 (1031, 'Üretim', 'Operatör'),
 (2061, 'Bilgi Teknolojileri', 'Yazılım Mühendisi'),
 (2185, 'İnsan Kaynakları', 'Uzman Yardımcısı'),
 (3024, 'Pazarlama', 'Marka Uzmanı'),
 (3478, 'Ar-Ge', 'Ar-Ge Mühendisi'),
 (4120, 'Üretim', 'Kalite Kontrol Uzmanı'),
 (4452, 'Lojistik', 'Depo Sorumlusu'),
 (4729, 'Teknik Hizmetler', 'Teknisyen'),
 (5185, 'Muhasebe', 'Uzman');
SET IDENTITY_INSERT [kadro] OFF;
GO

-- 4. ÖZLÜK (kim hangi kadroda, ne zamandan beri; BitisTarihi boşsa hâlâ çalışıyor)
CREATE TABLE [ozluk] (
    [OzlukId]       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PersonelId]    INT NULL,
    [KadroId]       INT NULL,
    [BaslamaTarihi] DATE NULL,
    [BitisTarihi]   DATE NULL,
    CONSTRAINT [FK_ozluk_personel] FOREIGN KEY ([PersonelId]) REFERENCES [personel] ([PersonelId]),
    CONSTRAINT [FK_ozluk_kadro]    FOREIGN KEY ([KadroId])    REFERENCES [kadro] ([KadroId])
);
GO

INSERT INTO [ozluk] ([PersonelId], [KadroId], [BaslamaTarihi], [BitisTarihi]) VALUES
 (1011, 1010, '2021-01-11', NULL),
 (1021, 1031, '2020-03-02', NULL),
 (1031, 2061, '2018-09-03', NULL),
 (1041, 2185, '2016-05-02', '2023-10-31'),
 (1051, 3024, '2022-06-20', NULL),
 (1061, 3478, '2019-10-14', NULL),
 (1071, 4120, '2023-02-06', NULL),
 (1081, 4452, '2017-01-09', NULL),
 (1091, 4729, '2021-03-08', '2024-06-28'),
 (2011, 5185, '2015-06-01', NULL),
 (2021, 2061, '2024-09-02', NULL),
 (2031, 1031, '2019-04-15', '2022-12-30');
GO

-- 5. İZİN (bir kısmı bugünü kapsıyor ki özet ekranındaki "bugün izinli" kartı boş görünmesin)
CREATE TABLE [izin] (
    [IzinId]          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PersonelId]      INT NULL,
    [BaslangicTarihi] DATE NULL,
    [BitisTarihi]     DATE NULL,
    [GunSayisi]       INT NULL,
    CONSTRAINT [FK_izin_personel] FOREIGN KEY ([PersonelId]) REFERENCES [personel] ([PersonelId])
);
GO

DECLARE @bugun DATE = CAST(GETDATE() AS DATE);
INSERT INTO [izin] ([PersonelId], [BaslangicTarihi], [BitisTarihi], [GunSayisi]) VALUES
 (1011, DATEADD(DAY, -1, @bugun),   DATEADD(DAY, 2, @bugun),    4),
 (1061, @bugun,                     DATEADD(DAY, 1, @bugun),    2),
 (1021, DATEADD(DAY, -40, @bugun),  DATEADD(DAY, -36, @bugun),  5),
 (1031, DATEADD(DAY, -75, @bugun),  DATEADD(DAY, -73, @bugun),  3),
 (1051, DATEADD(DAY, -20, @bugun),  DATEADD(DAY, -20, @bugun),  1),
 (1071, DATEADD(DAY, -110, @bugun), DATEADD(DAY, -106, @bugun), 5),
 (1081, DATEADD(DAY, 14, @bugun),   DATEADD(DAY, 18, @bugun),   5),
 (2011, DATEADD(DAY, -55, @bugun),  DATEADD(DAY, -54, @bugun),  2),
 (2021, DATEADD(DAY, -8, @bugun),   DATEADD(DAY, -6, @bugun),   3);
GO

-- 6. MUHASEBE (bu ay ve geçen ayın bordrosu; NetMaas = Brüt - Kesinti + Ek Ödeme)
CREATE TABLE [muhasebe] (
    [MuhasebeId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PersonelId] INT NULL,
    [DonemYil]   INT NULL,
    [DonemAy]    INT NULL,
    [BrutMaas]   DECIMAL(10,2) NULL,
    [Kesinti]    DECIMAL(10,2) NULL,
    [EkOdeme]    DECIMAL(10,2) NULL,
    [NetMaas]    DECIMAL(10,2) NULL,
    [OdemeTarih] DATE NULL,
    CONSTRAINT [FK_muhasebe_personel] FOREIGN KEY ([PersonelId]) REFERENCES [personel] ([PersonelId])
);
GO

DECLARE @buAy DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
DECLARE @gecenAy DATE = DATEADD(MONTH, -1, @buAy);
DECLARE @maaslar TABLE (PersonelId INT, Brut DECIMAL(10,2), Kesinti DECIMAL(10,2), Ek DECIMAL(10,2));
INSERT INTO @maaslar VALUES
 (1011, 42000, 3500, 2000), (1021, 40000, 3300, 0),    (1031, 68000, 6200, 3000),
 (1051, 45000, 3800, 1500), (1061, 72000, 6600, 0),    (1071, 41000, 3400, 1000),
 (1081, 39000, 3200, 0),    (2011, 58000, 5100, 2500), (2021, 52000, 4600, 0);

INSERT INTO [muhasebe] ([PersonelId], [DonemYil], [DonemAy], [BrutMaas], [Kesinti], [EkOdeme], [NetMaas], [OdemeTarih])
SELECT PersonelId, YEAR(d.Donem), MONTH(d.Donem), Brut, Kesinti, Ek, Brut - Kesinti + Ek, EOMONTH(d.Donem)
FROM @maaslar CROSS JOIN (VALUES (@gecenAy), (@buAy)) AS d(Donem);
GO

-- 7. VARDİYA (son günlerin vardiyaları)
CREATE TABLE [vardiya] (
    [VardiyaId]          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PersonelId]         INT NULL,
    [BaslangicTarihSaat] DATETIME NULL,
    [BitisTarihSaat]     DATETIME NULL,
    [ToplamSaat]         DECIMAL(5,2) NULL,
    [Aciklama]           VARCHAR(200) NULL,
    CONSTRAINT [FK_vardiya_personel] FOREIGN KEY ([PersonelId]) REFERENCES [personel] ([PersonelId])
);
GO

DECLARE @gun DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);
INSERT INTO [vardiya] ([PersonelId], [BaslangicTarihSaat], [BitisTarihSaat], [ToplamSaat], [Aciklama]) VALUES
 (1021, DATEADD(HOUR, 8,  DATEADD(DAY, -2, @gun)), DATEADD(MINUTE, 990,  DATEADD(DAY, -2, @gun)), 8.50, 'Gündüz Vardiyası'),
 (1071, DATEADD(HOUR, 16, DATEADD(DAY, -2, @gun)), DATEADD(HOUR, 24,     DATEADD(DAY, -2, @gun)), 8.00, 'Akşam Vardiyası'),
 (1081, DATEADD(HOUR, 0,  DATEADD(DAY, -1, @gun)), DATEADD(HOUR, 8,      DATEADD(DAY, -1, @gun)), 8.00, 'Gece Vardiyası'),
 (1021, DATEADD(HOUR, 8,  DATEADD(DAY, -1, @gun)), DATEADD(MINUTE, 990,  DATEADD(DAY, -1, @gun)), 8.50, 'Gündüz Vardiyası'),
 (1071, DATEADD(HOUR, 16, DATEADD(DAY, -1, @gun)), DATEADD(HOUR, 24,     DATEADD(DAY, -1, @gun)), 8.00, 'Akşam Vardiyası'),
 (1081, DATEADD(HOUR, 8,  @gun),                   DATEADD(MINUTE, 990,  @gun),                   8.50, 'Gündüz Vardiyası'),
 (1021, DATEADD(HOUR, 16, @gun),                   DATEADD(HOUR, 24,     @gun),                   8.00, 'Akşam Vardiyası');
GO

SET NOEXEC OFF;
GO
