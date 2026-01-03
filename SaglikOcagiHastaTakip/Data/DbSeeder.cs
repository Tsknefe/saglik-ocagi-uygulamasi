using Microsoft.Data.SqlClient;
using System;
using System.Configuration;

namespace SaglikOcagiHastaTakip.Data
{
    public static class DbSeeder
    {
        public static void EnsureCreatedAndSeed()
        {
            var cs = ConfigurationManager.ConnectionStrings["Db"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("App.config içinde ConnectionStrings['Db'] bulunamadı.");

            using var con = new SqlConnection(cs);
            con.Open();

            // 1) Tablolar
            EnsureTables(con);

            // 2) Seed veriler
            EnsureSeed(con);
        }

        private static void EnsureTables(SqlConnection con)
        {
            // Not: Burada tablo şemalarını, senin projende kullandığın kolonlara göre yazdım.
            // Eğer kolon isimlerin farklıysa, burayı proje tablolarına göre ayarla.

            Exec(con, @"
IF OBJECT_ID('dbo.Poliklinik', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Poliklinik(
        PoliklinikId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PoliklinikAdi NVARCHAR(100) NOT NULL,
        GecerliMi BIT NOT NULL DEFAULT(1)
    );
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.Doktor', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doktor(
        DoktorKodu NVARCHAR(20) NOT NULL PRIMARY KEY,
        Ad NVARCHAR(50) NOT NULL,
        Soyad NVARCHAR(50) NOT NULL
    );
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.SaglikPersoneli', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaglikPersoneli(
        PersonelKodu NVARCHAR(20) NOT NULL PRIMARY KEY,
        Ad NVARCHAR(50) NOT NULL,
        Soyad NVARCHAR(50) NOT NULL,
        Gorev NVARCHAR(50) NULL,
        Telefon NVARCHAR(20) NULL
    );
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.Kullanici', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kullanici(
        KullaniciId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
        Sifre NVARCHAR(100) NOT NULL,
        Yetki NVARCHAR(20) NOT NULL
    );
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.Hasta', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hasta(
        DosyaNo NVARCHAR(20) NOT NULL PRIMARY KEY,
        Ad NVARCHAR(50) NOT NULL,
        Soyad NVARCHAR(50) NOT NULL,
        KurumAdi NVARCHAR(100) NULL,
        TCKN NVARCHAR(11) NULL,
        DogumTarihi DATE NULL,
        Cinsiyet NVARCHAR(10) NULL,
        Telefon NVARCHAR(20) NULL,
        Eposta NVARCHAR(100) NULL,
        Adres NVARCHAR(250) NULL,
        Il NVARCHAR(50) NULL,
        Ilce NVARCHAR(50) NULL
    );
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.Sevk', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sevk(
        SevkId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        DosyaNo NVARCHAR(20) NOT NULL,
        SevkTarihi DATE NOT NULL,
        PoliklinikId INT NOT NULL,
        SiraNo INT NOT NULL,
        KayitSaati TIME NULL,
        CikisSaati TIME NULL
    );

    ALTER TABLE dbo.Sevk
        ADD CONSTRAINT FK_Sevk_Hasta
        FOREIGN KEY (DosyaNo) REFERENCES dbo.Hasta(DosyaNo);

    ALTER TABLE dbo.Sevk
        ADD CONSTRAINT FK_Sevk_Poliklinik
        FOREIGN KEY (PoliklinikId) REFERENCES dbo.Poliklinik(PoliklinikId);

    -- Aynı hasta aynı gün tek sevk (ödev isterine uygun)
    CREATE UNIQUE INDEX UX_Sevk_DosyaNo_SevkTarihi
        ON dbo.Sevk(DosyaNo, SevkTarihi);
END
");

            Exec(con, @"
IF OBJECT_ID('dbo.Islem', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Islem(
        IslemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SevkId INT NOT NULL,
        IslemAdi NVARCHAR(100) NOT NULL,
        DoktorKodu NVARCHAR(20) NOT NULL,
        Miktar INT NOT NULL,
        BirimFiyat DECIMAL(18,2) NOT NULL,
        TarihSaat DATETIME NOT NULL
    );

    ALTER TABLE dbo.Islem
        ADD CONSTRAINT FK_Islem_Sevk
        FOREIGN KEY (SevkId) REFERENCES dbo.Sevk(SevkId);

    ALTER TABLE dbo.Islem
        ADD CONSTRAINT FK_Islem_Doktor
        FOREIGN KEY (DoktorKodu) REFERENCES dbo.Doktor(DoktorKodu);
END
");
        }

        private static void EnsureSeed(SqlConnection con)
        {
            // Poliklinik
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Poliklinik)
BEGIN
    INSERT INTO dbo.Poliklinik (PoliklinikAdi, GecerliMi) VALUES
    (N'Dahiliye', 1),
    (N'Kardiyoloji', 1),
    (N'Çocuk Sağlığı', 1),
    (N'Ortopedi', 1),
    (N'Göz Hastalıkları', 1);
END
");

            // Doktor
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Doktor)
BEGIN
    INSERT INTO dbo.Doktor (DoktorKodu, Ad, Soyad) VALUES
    (N'DR001', N'Ahmet', N'Yılmaz'),
    (N'DR002', N'Ayşe', N'Demir'),
    (N'DR003', N'Mehmet', N'Kaya'),
    (N'DR004', N'Elif', N'Şahin');
END
");

            // Sağlık personeli
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.SaglikPersoneli)
BEGIN
    INSERT INTO dbo.SaglikPersoneli (PersonelKodu, Ad, Soyad, Gorev, Telefon) VALUES
    (N'SP001', N'Fatma', N'Kara', N'Hemşire', N'05551112233'),
    (N'SP002', N'Zeynep', N'Aydın', N'Ebe', N'05552223344'),
    (N'SP003', N'Ali', N'Çetin', N'Memur', N'05553334455');
END
");

            // Kullanıcı
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanici)
BEGIN
    INSERT INTO dbo.Kullanici (KullaniciAdi, Sifre, Yetki) VALUES
    (N'admin', N'1234', N'Admin'),
    (N'kullanici', N'1234', N'Normal');
END
");

            // Hasta
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Hasta)
BEGIN
    INSERT INTO dbo.Hasta
    (DosyaNo, Ad, Soyad, KurumAdi, TCKN, DogumTarihi, Cinsiyet,
     Telefon, Eposta, Adres, Il, Ilce)
    VALUES
    (N'1001', N'Ali', N'Veli', N'SGK', N'12345678901', '1995-05-10', N'Erkek',
     N'05554443322', N'ali@gmail.com', N'Merkez Mah.', N'Ankara', N'Çankaya'),

    (N'1002', N'Ayşe', N'Kaya', N'Bağkur', N'10987654321', '1990-09-20', N'Kadın',
     N'05556667788', N'ayse@gmail.com', N'Yıldız Mah.', N'İstanbul', N'Kadıköy');
END
");

            // Opsiyonel: demo sevk + işlem (istersen aç)
            Exec(con, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Sevk)
BEGIN
    INSERT INTO dbo.Sevk (DosyaNo, SevkTarihi, PoliklinikId, SiraNo, KayitSaati)
    VALUES (N'1001', CAST(GETDATE() AS date), 1, 1, CAST(GETDATE() AS time));
END

IF NOT EXISTS (SELECT 1 FROM dbo.Islem)
BEGIN
    INSERT INTO dbo.Islem (SevkId, IslemAdi, DoktorKodu, Miktar, BirimFiyat, TarihSaat)
    SELECT TOP 1 SevkId, N'Kan Tahlili', N'DR001', 1, 250, GETDATE()
    FROM dbo.Sevk
    WHERE DosyaNo = N'1001'
    ORDER BY SevkId DESC;
END
");
        }

        private static void Exec(SqlConnection con, string sql)
        {
            using var cmd = new SqlCommand(sql, con);
            cmd.CommandTimeout = 60;
            cmd.ExecuteNonQuery();
        }
    }
}
    