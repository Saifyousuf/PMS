SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.StoreProfile', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StoreProfile (
        Id int NOT NULL PRIMARY KEY CHECK (Id=1),
        Address nvarchar(300) NULL,
        PhonePrimary varchar(20) NOT NULL,
        PhoneSecondary varchar(20) NOT NULL,
        Email nvarchar(254) NOT NULL,
        Photo varbinary(max) NULL
    );
END;
IF NOT EXISTS (SELECT 1 FROM dbo.StoreProfile WHERE Id=1)
    INSERT dbo.StoreProfile (Id,PhonePrimary,PhoneSecondary,Email)
    VALUES (1,'01871726244','01805624266',N'saifhasan546em@gmail.com');
IF OBJECT_ID(N'dbo.SiteReviews', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SiteReviews (
        ReviewId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        DisplayName nvarchar(80) NOT NULL,
        Rating int NOT NULL CHECK (Rating BETWEEN 1 AND 5),
        Comment nvarchar(1000) NOT NULL,
        CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
        IsApproved bit NOT NULL DEFAULT 0
    );
END;
COMMIT TRANSACTION;
