USE EvcilHayvanTakipDB;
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

CREATE TRIGGER dbo.TR_Table_Appointments_Insert
ON dbo.Table_Appointments
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p
    SET p.status = N'Randevulu'
    FROM dbo.Table_Pets AS p
    INNER JOIN inserted AS i ON p.pet_id = i.pet_id;
END
GO

CREATE PROCEDURE dbo.sp_GetPetSummary
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        o.full_name AS Sahip_Adi,
        p.pet_name AS Hayvan_Adi,
        p.species AS Tur,
        p.weight_kg AS Kilo,
        p.status AS Durum
    FROM dbo.Table_Owners AS o
    INNER JOIN dbo.Table_Pets AS p ON o.owner_id = p.owner_id;
END
GO

INSERT INTO dbo.Table_Owners (full_name, phone) VALUES
    (N'Aslı Aslantaş', N'05550000001'),
    (N'Elif Yontar', N'05550000002');

INSERT INTO dbo.Table_Pets (owner_id, pet_name, species, weight_kg, status) VALUES
    (1, N'Misket', N'Kedi', 4.20, N'Aktif'),
    (2, N'Paşa', N'Köpek', 18.50, N'Aktif');

INSERT INTO dbo.Table_Appointments (pet_id, cost) VALUES
    (1, 1250.00),
    (2, 2400.00),
    (2, 950.00);

INSERT INTO dbo.Table_Vaccinations (pet_id, vaccine_name, applied_date) VALUES
    (1, N'Karma', '2026-10-15'),
    (2, N'Kuduz', '2026-11-01');
GO
USE EvcilHayvanTakipDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Pets_Listele
AS
BEGIN
    SELECT * FROM dbo.Table_Pets;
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
