USE FootballStatsDB;
GO

CREATE PROCEDURE sp_TransferYap
    @OyuncuID INT,
    @YeniTakimID INT,
    @Bonservis DECIMAL(18,2)
AS
BEGIN
    DECLARE @EskiTakimID INT;
    
    -- Mevcut takımı bulalım
    SELECT @EskiTakimID = takim_id FROM oyuncular WHERE id = @OyuncuID;

    -- 1. Oyuncunun takımını güncelleyelim
    UPDATE oyuncular SET takim_id = @YeniTakimID WHERE id = @OyuncuID;

    -- 2. Transfer geçmişine kayıt atalım
    INSERT INTO transfer_gecmisi (oyuncu_id, eski_takim_id, yeni_takim_id, bonservis_bedeli)
    VALUES (@OyuncuID, @EskiTakimID, @YeniTakimID, @Bonservis);

    PRINT 'Transfer başarıyla gerçekleşti ve geçmişe kaydedildi kanka!';
END;
GO