IF DB_ID(N'EvcilHayvanTakipOtomasyonu') IS NULL
BEGIN
    CREATE DATABASE EvcilHayvanTakipOtomasyonu;
END;
GO

USE EvcilHayvanTakipOtomasyonu;
GO

IF OBJECT_ID(N'dbo.Table_Vaccinations', N'U') IS NOT NULL DROP TABLE dbo.Table_Vaccinations;
IF OBJECT_ID(N'dbo.Table_Appointments', N'U') IS NOT NULL DROP TABLE dbo.Table_Appointments;
IF OBJECT_ID(N'dbo.Table_Pets', N'U') IS NOT NULL DROP TABLE dbo.Table_Pets;
IF OBJECT_ID(N'dbo.Table_Owners', N'U') IS NOT NULL DROP TABLE dbo.Table_Owners;
GO

CREATE TABLE dbo.Table_Owners (
    owner_id INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(120) NOT NULL,
    phone NVARCHAR(30) NULL
);

CREATE TABLE dbo.Table_Pets (
    pet_id INT IDENTITY(1,1) PRIMARY KEY,
    owner_id INT NOT NULL FOREIGN KEY REFERENCES dbo.Table_Owners(owner_id),
    pet_name NVARCHAR(80) NOT NULL,
    species NVARCHAR(50) NOT NULL,
    weight_kg DECIMAL(5,2) NOT NULL DEFAULT 0,
    status NVARCHAR(40) NOT NULL DEFAULT N'Aktif'
);

CREATE TABLE dbo.Table_Appointments (
    appointment_id INT IDENTITY(1,1) PRIMARY KEY,
    pet_id INT NOT NULL FOREIGN KEY REFERENCES dbo.Table_Pets(pet_id),
    appointment_date DATETIME NOT NULL DEFAULT GETDATE(),
    cost DECIMAL(10,2) NOT NULL DEFAULT 0
);

CREATE TABLE dbo.Table_Vaccinations (
    vaccination_id INT IDENTITY(1,1) PRIMARY KEY,
    pet_id INT NOT NULL FOREIGN KEY REFERENCES dbo.Table_Pets(pet_id),
    vaccine_name NVARCHAR(100) NOT NULL,
    applied_date DATE NOT NULL
);
GO

CREATE INDEX IX_Table_Pets_OwnerId ON dbo.Table_Pets(owner_id);
GO

CREATE OR ALTER TRIGGER dbo.TR_Table_Appointments_Insert
ON dbo.Table_Appointments
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p
    SET p.status = N'Randevulu'
    FROM dbo.Table_Pets AS p
    INNER JOIN inserted AS i ON p.pet_id = i.pet_id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetPetSummary
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.pet_id,
        p.owner_id,
        o.full_name AS Sahip_Adi,
        p.pet_name AS Hayvan_Adi,
        p.species AS Tur,
        p.weight_kg AS Kilo,
        p.status AS Durum
    FROM dbo.Table_Owners AS o
    INNER JOIN dbo.Table_Pets AS p ON o.owner_id = p.owner_id
    ORDER BY o.full_name, p.pet_name;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Pets_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Table_Pets ORDER BY pet_id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Pet_Ekle
    @owner_id INT,
    @pet_name NVARCHAR(100),
    @species NVARCHAR(50),
    @weight_kg DECIMAL(10,2),
    @status NVARCHAR(50)
AS
BEGIN
    INSERT INTO dbo.Table_Pets (owner_id, pet_name, species, weight_kg, status)
    VALUES (@owner_id, @pet_name, @species, @weight_kg, @status);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Pet_Guncelle
    @pet_id INT,
    @owner_id INT,
    @pet_name NVARCHAR(100),
    @species NVARCHAR(50),
    @weight_kg DECIMAL(10,2),
    @status NVARCHAR(50)
AS
BEGIN
    UPDATE dbo.Table_Pets
    SET owner_id = @owner_id,
        pet_name = @pet_name,
        species = @species,
        weight_kg = @weight_kg,
        status = @status
    WHERE pet_id = @pet_id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Pet_Sil
    @pet_id INT
AS
BEGIN
    DELETE FROM dbo.Table_Pets WHERE pet_id = @pet_id;
END;
GO

INSERT INTO dbo.Table_Owners (full_name, phone) VALUES
    (N'Aslı Aslantaş', N'05550000001'),
    (N'Elif Yontar',   N'05550000002'),
    (N'Mert Kaya',     N'05550000003'),
    (N'Zeynep Demir',  N'05550000004'),
    (N'Can Öztürk',    N'05550000005'),
    (N'Ece Arslan',    N'05550000006');

INSERT INTO dbo.Table_Pets (owner_id, pet_name, species, weight_kg, status)
SELECT o.owner_id, v.pet_name, v.species, v.weight_kg, v.status
FROM (VALUES
    (N'Aslı Aslantaş', N'Misket',  N'Kedi',  4.20,  N'Aktif'),
    (N'Aslı Aslantaş', N'Pamuk',   N'Kedi',  3.75,  N'Aktif'),
    (N'Elif Yontar',   N'Paşa',    N'Köpek', 18.50, N'Aktif'),
    (N'Elif Yontar',   N'Kont',    N'Köpek', 22.10, N'Aktif'),
    (N'Mert Kaya',     N'Limon',   N'Kuş',   0.12,  N'Aktif'),
    (N'Mert Kaya',     N'Badem',   N'Kedi',  4.80,  N'Aktif'),
    (N'Zeynep Demir',  N'Boncuk',  N'Kedi',  4.40,  N'Aktif'),
    (N'Zeynep Demir',  N'Duman',   N'Kedi',  5.10,  N'Aktif'),
    (N'Can Öztürk',    N'Rex',     N'Köpek', 27.40, N'Aktif'),
    (N'Can Öztürk',    N'Zeytin',  N'Kuş',   0.15,  N'Aktif'),
    (N'Ece Arslan',    N'Tarçın',  N'Kedi',  4.05,  N'Aktif'),
    (N'Ece Arslan',    N'Gofret',  N'Köpek', 14.20, N'Aktif')
) AS v(owner_name, pet_name, species, weight_kg, status)
INNER JOIN dbo.Table_Owners AS o ON o.full_name = v.owner_name;

INSERT INTO dbo.Table_Appointments (pet_id, cost)
SELECT p.pet_id, v.cost
FROM (VALUES
    (N'Misket', 1250.00),
    (N'Paşa',   2400.00),
    (N'Paşa',    950.00),
    (N'Boncuk', 1600.00),
    (N'Rex',    3100.00)
) AS v(pet_name, cost)
CROSS APPLY (SELECT TOP 1 pet_id FROM dbo.Table_Pets WHERE pet_name = v.pet_name) AS p;

INSERT INTO dbo.Table_Vaccinations (pet_id, vaccine_name, applied_date)
SELECT p.pet_id, v.vaccine_name, v.applied_date
FROM (VALUES
    (N'Misket', N'Karma',  '2026-10-15'),
    (N'Pamuk',  N'Karma',  '2026-10-20'),
    (N'Paşa',   N'Kuduz',  '2026-11-01'),
    (N'Rex',    N'Kuduz',  '2026-11-05'),
    (N'Tarçın', N'Lösemi', '2026-11-10')
) AS v(pet_name, vaccine_name, applied_date)
CROSS APPLY (SELECT TOP 1 pet_id FROM dbo.Table_Pets WHERE pet_name = v.pet_name) AS p;
GO