CREATE TABLE puan_durumu_verileri (
    Lig NVARCHAR(50),
    Takim NVARCHAR(50),
    O INT,
    G INT,
    B INT,
    M INT,
    AG INT,
    YG INT,
    AV INT,
    P INT
);
GO

INSERT INTO puan_durumu_verileri (Lig, Takim, O, G, B, M, AG, YG, AV, P)
VALUES 
('Trendyol Süper Lig', 'Galatasaray', 32, 23, 5, 4, 73, 27, 46, 74),
('Trendyol Süper Lig', 'Fenerbahçe', 32, 20, 10, 2, 71, 34, 37, 70),
('Trendyol Süper Lig', 'Trabzonspor', 32, 19, 9, 4, 59, 35, 24, 66),
('Trendyol Süper Lig', 'Beşiktaş', 32, 17, 8, 7, 56, 36, 20, 59),
('Trendyol Süper Lig', 'Göztepe', 32, 13, 13, 6, 40, 28, 12, 52),
('Trendyol Süper Lig', 'Başakşehir', 32, 14, 9, 9, 53, 34, 19, 51),
('Trendyol Süper Lig', 'Samsunspor', 32, 12, 12, 8, 43, 42, 1, 48),
('Trendyol Süper Lig', 'Rizespor', 32, 10, 10, 12, 44, 46, -2, 40),
('Trendyol Süper Lig', 'Konyaspor', 32, 10, 10, 12, 42, 45, -3, 40),
('Trendyol Süper Lig', 'Kocaelispor', 32, 9, 10, 13, 26, 36, -10, 37),
('Trendyol Süper Lig', 'Gaziantep FK', 32, 9, 10, 13, 41, 54, -13, 37),
('Trendyol Süper Lig', 'Alanyaspor', 32, 6, 16, 10, 37, 38, -1, 34),
('Trendyol Süper Lig', 'Kasımpaşa', 32, 7, 11, 14, 30, 46, -16, 32),
('Trendyol Süper Lig', 'Eyüpspor', 32, 7, 8, 17, 26, 45, -19, 29),
('Trendyol Süper Lig', 'Antalyaspor', 32, 7, 8, 17, 30, 51, -21, 29),
('Trendyol Süper Lig', 'Gençlerbirliği', 32, 7, 7, 18, 30, 45, -15, 28),
('Trendyol Süper Lig', 'Kayserispor', 32, 5, 12, 15, 24, 58, -34, 27),
('Trendyol Süper Lig', 'Karagümrük', 32, 6, 6, 20, 28, 53, -25, 24);
GO


CREATE OR ALTER VIEW vw_PuanDurumu AS
SELECT 
    Lig, 
    Takim, 
    O, 
    G, 
    B, 
    M, 
    AG, 
    YG, 
    AV, 
    P 
FROM puan_durumu_verileri;
GO