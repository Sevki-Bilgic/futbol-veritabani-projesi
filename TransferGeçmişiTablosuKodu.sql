USE FootballStatsDB;
GO

CREATE TABLE transfer_gecmisi (
    id INT PRIMARY KEY IDENTITY(1,1),
    oyuncu_id INT NOT NULL,
    eski_takim_id INT,
    yeni_takim_id INT,
    transfer_tarihi DATETIME DEFAULT GETDATE(),
    bonservis_bedeli DECIMAL(18, 2), -- 2026 piyasası malum, rakamlar büyük :)
    CONSTRAINT FK_Transfer_Oyuncu FOREIGN KEY (oyuncu_id) REFERENCES oyuncular(id),
    CONSTRAINT FK_Transfer_EskiTakim FOREIGN KEY (eski_takim_id) REFERENCES takimlar(id),
    CONSTRAINT FK_Transfer_YeniTakim FOREIGN KEY (yeni_takim_id) REFERENCES takimlar(id)
);
GO