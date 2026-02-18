IF DB_ID('DenTrackingDb') IS NULL
BEGIN
    CREATE DATABASE DenTrackingDb;
END
GO

USE DenTrackingDb;
GO

IF OBJECT_ID('dbo.GoalEntries', 'U') IS NOT NULL DROP TABLE dbo.GoalEntries;
IF OBJECT_ID('dbo.Notes', 'U') IS NOT NULL DROP TABLE dbo.Notes;
IF OBJECT_ID('dbo.Goals', 'U') IS NOT NULL DROP TABLE dbo.Goals;
IF OBJECT_ID('dbo.Recommendations', 'U') IS NOT NULL DROP TABLE dbo.Recommendations;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(512) NOT NULL,
    PasswordEncrypted NVARCHAR(2048) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    BirthDate DATE NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

CREATE TABLE dbo.Goals
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Period NVARCHAR(100) NOT NULL,
    Importance TINYINT NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT(0),
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Goals_Users_UserId FOREIGN KEY (UserId)
        REFERENCES dbo.Users (Id)
);
GO

CREATE TABLE dbo.GoalEntries
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    GoalId INT NOT NULL,
    UserId INT NOT NULL,
    EntryDate DATE NOT NULL,
    EntryTime TIME NOT NULL,
    DurationMinutes INT NOT NULL,
    Applied BIT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_GoalEntries_Goals_GoalId FOREIGN KEY (GoalId)
        REFERENCES dbo.Goals (Id),
    CONSTRAINT FK_GoalEntries_Users_UserId FOREIGN KEY (UserId)
        REFERENCES dbo.Users (Id)
);
GO

CREATE TABLE dbo.Notes
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    [Text] NVARCHAR(MAX) NOT NULL,
    ImagePath NVARCHAR(512) NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Notes_Users_UserId FOREIGN KEY (UserId)
        REFERENCES dbo.Users (Id)
);
GO

CREATE TABLE dbo.Recommendations
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    [Text] NVARCHAR(MAX) NOT NULL,
    IsActive BIT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL
);
GO

INSERT INTO dbo.Recommendations (Title, [Text], IsActive, CreatedAt)
VALUES
(N'Gunde Iki Kez Fircalama', N'Dislerinizi sabah ve gece en az iki dakika fircalayin.', 1, SYSUTCDATETIME()),
(N'Dis Ipi Kullanimi', N'Gunluk dis ipi kullanimi ara yuz curuklerini azaltir.', 1, SYSUTCDATETIME()),
(N'Dil Temizligi', N'Dil temizligi agiz kokusunu azaltir.', 1, SYSUTCDATETIME()),
(N'Sekeri Sinirla', N'Sekerli atistirmalari azaltarak curuk riskini dusurebilirsiniz.', 1, SYSUTCDATETIME()),
(N'Asitli Icecek Sonrasi Bekle', N'Asitli iceceklerden sonra dis fircalamadan once 30 dakika bekleyin.', 1, SYSUTCDATETIME()),
(N'Su Tuketimi', N'Yeterli su tuketimi tukuruk dengesini korur.', 1, SYSUTCDATETIME()),
(N'Yumusak Firca', N'Dis etlerinizi korumak icin yumusak firca kullanin.', 1, SYSUTCDATETIME()),
(N'Florurlu Macun', N'Florurlu dis macunu mineyi guclendirir.', 1, SYSUTCDATETIME()),
(N'Rutin Kontrol', N'Alti ayda bir dis hekimi kontrolu yaptirin.', 1, SYSUTCDATETIME()),
(N'Gece Atistirmasi', N'Gece atistirma yaptiysaniz dis temizligini atlamayin.', 1, SYSUTCDATETIME()),
(N'Sekersiz Sakiz', N'Sekersiz sakiz tukuruk akisina yardimci olur.', 1, SYSUTCDATETIME()),
(N'Dis Sikma Takibi', N'Dis sikma problemlerinde hekimden destek alin.', 1, SYSUTCDATETIME()),
(N'Firca Degisimi', N'Dis fircanizi ortalama uc ayda bir degistirin.', 1, SYSUTCDATETIME()),
(N'Beslenme Dengesi', N'Dengeli beslenme dis eti sagligini destekler.', 1, SYSUTCDATETIME()),
(N'Agiz Calkalama', N'Alkolsuz gargara gunluk bakima destek olur.', 1, SYSUTCDATETIME());
GO

