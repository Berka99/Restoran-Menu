USE master;
GO

-- Laptopta eski çer çöp veritabanı varsa acımadan silsin
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'RestoranVT')
BEGIN
    ALTER DATABASE RestoranVT SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RestoranVT;
END
GO

-- Tertemiz yeni veritabanını kuruyoruz
CREATE DATABASE RestoranVT;
GO
USE RestoranVT;
GO

-- Sadece iskelet tabloları kuruyoruz (İçini C# dolduracak!)
CREATE TABLE Kategoriler (
    KategoriId INT PRIMARY KEY IDENTITY(1,1),
    KategoriAdi NVARCHAR(100) NOT NULL
);

CREATE TABLE Urunler (
    UrunId INT PRIMARY KEY IDENTITY(1,1),
    UrunAdi NVARCHAR(100) NOT NULL,
    BirimFiyat DECIMAL(18,2) NOT NULL,
    KategoriId INT FOREIGN KEY REFERENCES Kategoriler(KategoriId),
    Aciklama NVARCHAR(255)
);

CREATE TABLE Masalar (
    MasaId INT PRIMARY KEY IDENTITY(1,1),
    MasaNo NVARCHAR(20) NOT NULL,
    Bolge NVARCHAR(50) NOT NULL, 
    Durum INT DEFAULT 0 
);

CREATE TABLE Siparisler (
    SiparisId INT PRIMARY KEY IDENTITY(1,1),
    MasaId INT NOT NULL,
    UrunId INT NOT NULL,
    Adet INT DEFAULT 1,
    Tutar DECIMAL(18,2) NOT NULL,
    SiparisZamani DATETIME DEFAULT GETDATE(),
    Durum INT DEFAULT 0,
    SiparisNotu NVARCHAR(255) NULL 
);