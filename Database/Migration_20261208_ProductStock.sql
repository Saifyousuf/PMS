-- Run in PharmacyManagementSystem. Existing quantities remain unknown until entered.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.mProduct', N'U') IS NULL
    THROW 50000, 'The product catalog table is missing.', 1;

IF COL_LENGTH(N'dbo.mProduct', N'StockQuantity') IS NULL
    ALTER TABLE dbo.mProduct ADD StockQuantity int NULL
        CONSTRAINT CK_mProduct_StockQuantity CHECK (StockQuantity >= 0);

IF COL_LENGTH(N'dbo.mProduct', N'ReorderLevel') IS NULL
    ALTER TABLE dbo.mProduct ADD ReorderLevel int NOT NULL
        CONSTRAINT DF_mProduct_ReorderLevel DEFAULT (5)
        CONSTRAINT CK_mProduct_ReorderLevel CHECK (ReorderLevel >= 0);

COMMIT TRANSACTION;
