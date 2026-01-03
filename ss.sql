IF NOT EXISTS (SELECT 1 FROM Sevk)
BEGIN
    INSERT INTO Sevk
    (DosyaNo, SevkTarihi, PoliklinikId, SiraNo, KayitSaati)
    VALUES
    ('1001', CAST(GETDATE() AS date), 1, 1, CAST(GETDATE() AS time));
END

IF NOT EXISTS (SELECT 1 FROM Islem)
BEGIN
    INSERT INTO Islem
    (SevkId, IslemAdi, DoktorKodu, Miktar, BirimFiyat, TarihSaat)
    SELECT
        SevkId, 'Kan Tahlili', 'DR001', 1, 250, GETDATE()
    FROM Sevk
    WHERE DosyaNo = '1001';
END
