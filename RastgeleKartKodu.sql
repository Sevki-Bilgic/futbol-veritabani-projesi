UPDATE ist
SET 
    ist.sari_kart = 
        CASE 
            WHEN R.SariZar < 15 THEN ABS(CHECKSUM(NEWID())) % 3 
            
            WHEN R.SariZar < 55 THEN 3 + (ABS(CHECKSUM(NEWID())) % 4)
            
            WHEN R.SariZar < 85 THEN 7 + (ABS(CHECKSUM(NEWID())) % 3)
            
            WHEN R.SariZar < 97 THEN 10 + (ABS(CHECKSUM(NEWID())) % 2)
            
            ELSE 12 
        END,
        
    ist.kirmizi_kart = 
        CASE
            WHEN R.KirmiziZar < 80 THEN 0 
            WHEN R.KirmiziZar < 96 THEN 1 
            ELSE 2 
        END
FROM oyuncu_istatistikleri ist
CROSS APPLY (
    SELECT 
        ABS(CHECKSUM(NEWID())) % 100 AS SariZar, 
        ABS(CHECKSUM(NEWID())) % 100 AS KirmiziZar
) R
WHERE ist.sari_kart = 0 AND ist.kirmizi_kart = 0;