USE FootballStatsDB;
GO

-- Gol ve Asist sayıları 0'dan küçük olamaz
ALTER TABLE oyuncu_istatistikleri 
ADD CONSTRAINT CK_GolSayisi CHECK (gol_sayisi >= 0),
    CONSTRAINT CK_AsistSayisi CHECK (asist_sayisi >= 0);

-- Maç sayısı eksi olamaz
ALTER TABLE oyuncu_istatistikleri 
ADD CONSTRAINT CK_MacSayisi CHECK (mac_sayisi >= 0);