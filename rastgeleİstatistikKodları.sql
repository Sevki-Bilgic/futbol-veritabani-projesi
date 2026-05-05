UPDATE ist
SET 
    ist.mac_sayisi = ABS(CHECKSUM(NEWID()) % 38) + 1, 
    
    ist.gol_sayisi = CASE 
        WHEN v.Mevki LIKE '%Santrafor%' THEN ABS(CHECKSUM(NEWID()) % 22) + 4
        WHEN v.Mevki LIKE '%Kanat%' OR v.Mevki LIKE '%Ofansif%' THEN ABS(CHECKSUM(NEWID()) % 15) + 2
        WHEN v.Mevki LIKE '%Merkez%' OR v.Mevki LIKE '%Defansif%' THEN ABS(CHECKSUM(NEWID()) % 6)
        WHEN v.Mevki LIKE '%Bek%' OR v.Mevki LIKE '%Stoper%' THEN ABS(CHECKSUM(NEWID()) % 3)
        WHEN v.Mevki = 'Kaleci' THEN 0
        ELSE ABS(CHECKSUM(NEWID()) % 4) 
    END,

    ist.asist_sayisi = CASE 
        WHEN v.Mevki LIKE '%Merkez%' OR v.Mevki LIKE '%Ofansif%' OR v.Mevki LIKE '%Kanat%' THEN ABS(CHECKSUM(NEWID()) % 15) + 3
        WHEN v.Mevki LIKE '%Bek%' THEN ABS(CHECKSUM(NEWID()) % 10)
        WHEN v.Mevki LIKE '%Santrafor%' THEN ABS(CHECKSUM(NEWID()) % 7)
        WHEN v.Mevki LIKE '%Stoper%' OR v.Mevki LIKE '%Defansif%' THEN ABS(CHECKSUM(NEWID()) % 3)
        WHEN v.Mevki = 'Kaleci' THEN 0
        ELSE ABS(CHECKSUM(NEWID()) % 4)
    END
FROM dbo.oyuncu_istatistikleri ist
INNER JOIN dbo.v_OyuncuDetay v ON ist.oyuncu_id = v.OyuncuID;