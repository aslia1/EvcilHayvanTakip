USE EvcilHayvanTakipOtomasyonu;
GO

-- 1. Sahipler ve tüm hayvanları
SELECT
    o.full_name AS Sahip_Adi,
    p.pet_name AS Hayvan_Adi,
    p.species AS Tur,
    p.weight_kg AS Kilo,
    p.status AS Durum
FROM dbo.Table_Owners AS o
INNER JOIN dbo.Table_Pets AS p ON o.owner_id = p.owner_id
ORDER BY o.full_name, p.pet_name;

-- 2. En çok harcama yapılan evcil hayvan
SELECT TOP 1
    p.pet_name AS Hayvan_Adi,
    COUNT(a.appointment_id) AS Randevu_Sayisi,
    SUM(a.cost) AS Toplam_Harcama
FROM dbo.Table_Pets AS p
INNER JOIN dbo.Table_Appointments AS a ON p.pet_id = a.pet_id
GROUP BY p.pet_id, p.pet_name
ORDER BY Toplam_Harcama DESC;

-- 3. Tür bazlı adet ve ortalama kilo
SELECT
    p.species AS Tur,
    COUNT(*) AS Adet,
    AVG(p.weight_kg) AS Ortalama_Kilo
FROM dbo.Table_Pets AS p
GROUP BY p.species;
GO