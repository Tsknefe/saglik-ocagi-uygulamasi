CREATE TABLE SaglikPersoneli (
    PersonelKodu NVARCHAR(20) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Gorev NVARCHAR(50) NULL,      -- Hemşire, Ebe, Memur vs.
    Telefon NVARCHAR(20) NULL
);
