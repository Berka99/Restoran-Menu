USE master;
GO
-- Eski veritabanını tamamen temizle
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'RestoranVT')
BEGIN
    ALTER DATABASE RestoranVT SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RestoranVT;
END
GO

CREATE DATABASE RestoranVT;
GO
USE RestoranVT;
GO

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

-- İŞTE KRİTİK NOKTA: SiparisNotu sütunu eklendi!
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

-- ==========================================
-- YENİ FAST-FOOD MENÜSÜNÜ VE MASALARI BASIYORUZ
-- ==========================================
INSERT INTO Kategoriler (KategoriAdi) VALUES ('Ana Yemekler'), ('İçecekler');

INSERT INTO Urunler (UrunAdi, BirimFiyat, KategoriId, Aciklama) VALUES 
('Çıtır Tavuk Burger', 160.00, 1, 'Özel sos, çıtır tavuk, marul, turşu'),
('Patates Kızartması', 60.00, 1, 'Büyük boy tırtıklı patates'),
('Çıtır Soğan Halkası', 50.00, 1, '10 adet, barbekü sos ile'),
('Karışık Pizza', 240.00, 1, 'Sucuk, sosis, kaşar, mısır, zeytin'),
('Milkshake Çilek', 70.00, 2, 'Buz gibi, çilekli ve kremalı'),
('Buzlu Çay (Şeftali)', 45.00, 2, 'Buz ve limon dilimi ile ferahlatıcı');

INSERT INTO Masalar (MasaNo, Bolge) VALUES 
('Salon 1', 'SALON'), ('Salon 2', 'SALON'), ('Salon 3', 'SALON'),
('Teras 1', 'TERAS'), ('Teras 2', 'TERAS'),
('Bahçe 1', 'BAHÇE'), ('Bahçe 2', 'BAHÇE');
