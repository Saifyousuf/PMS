-- Additional catalog snapshot. See ProductImageSources.csv for image and listing sources.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @seed TABLE (ProductName varchar(50), Price float, Category nvarchar(50), ImageKey varchar(40));
INSERT INTO @seed VALUES
    (N'JUMPER PULSE OXIMETER   JPD-500 D DEVICE', 1725.00, N'Surgical Product', N'lazz-076'),
    (N'OMRON BLOOD PRESSURE MONITOR  HME-7121J DEVIC...', 4493.00, N'Surgical Product', N'lazz-077'),
    (N'GLUCOLAB BLOOD GLUCOSE MONITORING DEVICE', 1665.00, N'Surgical Product', N'lazz-078'),
    (N'ROSSMAX AIR MATTRESS  MODEL: AM30 DEVICE', 6028.20, N'Surgical Product', N'lazz-079'),
    (N'NIACIDE ADVANCE 30gm Gel', 1700, N'Personal Care', N'lazz-080'),
    (N'GM FOLIIFIX SERUM 50 G SERUM', 2090, N'Personal Care', N'lazz-081'),
    (N'SEALER 50GM Cream', 1300, N'Personal Care', N'lazz-082'),
    (N'LUMBER CORSET BELT OAC  SIZE: S-M-L-XL-XXL SU...', 1817, N'Personal Care', N'lazz-083'),
    (N'NORET 28 Tab', 23.52, N'Women''s Care', N'lazz-084'),
    (N'UBICARE 60 MG Cap', 19, N'Women''s Care', N'lazz-085'),
    (N'SENORA ULTRATHIN 8 PC Toiletries', 150, N'Women''s Care', N'lazz-086'),
    (N'BENOSTAR M- WASH 250 ML Mouth Wash', 200, N'Dental & Oral Care', N'lazz-087'),
    (N'GLIPITA M XR 500 MG TABLET', 18, N'Diabetic Care', N'lazz-088'),
    (N'GENSULIN R 100 IU VIAL INSULIN', 415, N'Diabetic Care', N'lazz-089'),
    (N'VIGLITA 50 MG Tab', 16, N'Diabetic Care', N'lazz-090'),
    (N'PURNAVA VITAMIN E FOOD', 180, N'Supplements & Vitamins', N'lazz-091'),
    (N'SADURI 225ml Syrup', 150, N'Supplements & Vitamins', N'lazz-092'),
    (N'ALKULI 100 ML Syrup', 75, N'Supplements & Vitamins', N'lazz-093'),
    (N'KODOMO BABY HAIR & BODY WASH 400 ML Toiletrie...', 1133, N'Baby Products', N'lazz-094'),
    (N'SAVLON SOAP MEN 100 GM Toiletries', 55, N'Baby Products', N'lazz-095'),
    (N'SAVLON SOAP M 100 GM Toiletries', 55, N'Baby Products', N'lazz-096'),
    (N'SAVLON SOAP 100 GM Toiletries', 65, N'Baby Products', N'lazz-097');
DECLARE @base int;
SELECT @base=ISNULL(MAX(pID),0) FROM dbo.mProduct WITH (UPDLOCK,HOLDLOCK);
INSERT INTO dbo.mProduct (pID,pName,Price,CatalogCategory,ImageKey)
SELECT @base + ROW_NUMBER() OVER (ORDER BY s.ImageKey),s.ProductName,s.Price,s.Category,s.ImageKey
FROM @seed s WHERE NOT EXISTS (SELECT 1 FROM dbo.mProduct p WHERE p.pName=s.ProductName);
COMMIT TRANSACTION;
