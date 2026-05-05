USE FootballStatsDB;
GO

CREATE TRIGGER tr_YeniOyuncuEklendigindeIstatistikAc
ON oyuncular
AFTER INSERT
AS
BEGIN
    -- Yeni eklenen oyuncunun ID'sini al ve istatistik tablosunda yerini aç
    INSERT INTO oyuncu_istatistikleri (oyuncu_id, mac_sayisi, gol_sayisi, asist_sayisi, sari_kart, kirmizi_kart)
    SELECT id, 0, 0, 0, 0, 0 FROM inserted;
END;
GO