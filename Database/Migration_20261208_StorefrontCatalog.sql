-- Catalog snapshot for the SINDROM demonstration. Source URLs are in ProductImageSources.csv.
-- Run in the project database after the base catalog migration.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.mProduct', N'U') IS NULL THROW 50000, 'Product catalog is missing.', 1;
IF COL_LENGTH(N'dbo.mProduct', N'CatalogCategory') IS NULL
    ALTER TABLE dbo.mProduct ADD CatalogCategory nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.mProduct', N'ImageKey') IS NULL
    ALTER TABLE dbo.mProduct ADD ImageKey varchar(40) NULL;
COMMIT TRANSACTION;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @seed TABLE (ProductName varchar(50), Price float, Category nvarchar(50), ImageKey varchar(40));
INSERT INTO @seed VALUES
    ('NAPADOL 325MG/37.5MG Tab', 9.20, 'Prescription Medicine', 'lazz-001'),
    ('NEUROCARE .. Tab', 300, 'Prescription Medicine', 'lazz-002'),
    ('ISPERGUL 120 MG Powder', 450, 'Prescription Medicine', 'lazz-003'),
    ('RAVU 100MG Cap', 300, 'Prescription Medicine', 'lazz-004'),
    ('GINTEX 500 MG Cap', 18.80, 'Prescription Medicine', 'lazz-005'),
    ('CORALCAL D 500MG/200IU Tab', 14.20, 'Prescription Medicine', 'lazz-006'),
    ('UROKIT PLUS 200ML Oral Solution', 180.00, 'Prescription Medicine', 'lazz-007'),
    ('MONTAIR 10 MG Tab', 15.80, 'Prescription Medicine', 'lazz-008'),
    ('VALEX CR 500 MG Tab', 13, 'Prescription Medicine', 'lazz-009'),
    ('DORMICUM 7.5 MG Tab', 22, 'Prescription Medicine', 'lazz-010'),
    ('SYSTEAR 10ML Eye Drop', 250, 'Prescription Medicine', 'lazz-011'),
    ('ARIPRA 10 MG Tab', 5, 'Prescription Medicine', 'lazz-012'),
    ('MIRAPRO 15 MG Tab', 8.10, 'Prescription Medicine', 'lazz-013'),
    ('TRIDYL 5 MG TABLET', 12, 'Prescription Medicine', 'lazz-014'),
    ('FIMOXYCLAV 625 MG Tab', 35, 'Prescription Medicine', 'lazz-015'),
    ('FLUCLOX 500 MG Cap', 14, 'Prescription Medicine', 'lazz-016'),
    ('FILFRESH 3 MG Tab', 3.01, 'Prescription Medicine', 'lazz-017'),
    ('PRONOR 5 MG Tab', 9.07, 'Prescription Medicine', 'lazz-018'),
    ('MELATRIN 30G Cream', 200, 'Prescription Medicine', 'lazz-019'),
    ('PERKINIL 5 MG Tab', 1.25, 'Prescription Medicine', 'lazz-020'),
    ('JOYTRIP 150 MG Tab', 5.02, 'OTC Medicine', 'lazz-021'),
    ('HISTACIN 4 MG Tab', 0.29, 'OTC Medicine', 'lazz-022'),
    ('RIBOSON 5 MG Tab', 0.3, 'OTC Medicine', 'lazz-023'),
    ('VOLIGEL 50GM Gel', 97, 'OTC Medicine', 'lazz-024'),
    ('FAMOTACK  20 MG Tab', 4, 'OTC Medicine', 'lazz-025'),
    ('CALBO JR  250 MG Tab', 4, 'OTC Medicine', 'lazz-026'),
    ('ACE 500 Tab', 1.2, 'OTC Medicine', 'lazz-027'),
    ('AMODIS 400 MG Tab', 1.7, 'OTC Medicine', 'lazz-028'),
    ('GLYSUP 2.30 GM Suppository', 5, 'OTC Medicine', 'lazz-029'),
    ('NEBANOL PLUS 10 MG Ointment', 30.2, 'OTC Medicine', 'lazz-030'),
    ('BURNA 25 GM Cream', 60, 'OTC Medicine', 'lazz-031'),
    ('FAMOTACK  50 ML PFS', 55, 'OTC Medicine', 'lazz-032'),
    ('VIODIN 1% 100 ML Mouth Wash', 50, 'OTC Medicine', 'lazz-033'),
    ('ANTAZOL 0.05% NASAL DROPS', 18, 'OTC Medicine', 'lazz-034'),
    ('SECLO 20 MG Cap', 6, 'OTC Medicine', 'lazz-035'),
    ('SAVLON  60 Cream', 34, 'OTC Medicine', 'lazz-036'),
    ('V-PLEX 15 ML Drop', 22.07, 'OTC Medicine', 'lazz-037'),
    ('PERMIN  15 GM Cream', 25.17, 'OTC Medicine', 'lazz-038'),
    ('MILK OF MAGNESIA PLUS 120 ML Syrup', 95.29, 'OTC Medicine', 'lazz-039'),
    ('SOLAS  100 MG Tab', 1.15, 'OTC Medicine', 'lazz-040'),
    ('BACK REST  TYNOR SURGICAL', 3284.10, 'Surgical Product', 'lazz-041'),
    ('LUMBER CORSET TYNOR  SIZE: S-M-L-XL-XXL SURGI...', 2369.70, 'Surgical Product', 'lazz-042'),
    ('WRIST SPLINT AMBIDEXTROUS SIZE: S-M-L-XL-XXL ...', 1071.00, 'Surgical Product', 'lazz-043'),
    ('TAYLOR BRACE TYNOR  SURGICAL', 4673.30, 'Surgical Product', 'lazz-044'),
    ('HOT WATER BAG ELECTRIC SURGICAL', 360.00, 'Surgical Product', 'lazz-045'),
    ('BLOZIC 75GM SOAP', 760, 'Personal Care', 'lazz-046'),
    ('NIVEA LIP BALM 10 GM Toiletries', 90, 'Personal Care', 'lazz-047'),
    ('HIMALAYA FACE WASH OIL CLEAR LEMON 100 ML FAC...', 199, 'Personal Care', 'lazz-048'),
    ('GM-TAR 75 ML SHAMPOO', 1240, 'Personal Care', 'lazz-049'),
    ('BIOGEL 30 GM Gel', 1076, 'Personal Care', 'lazz-050'),
    ('WOMENS HORLICKS 400G FOOD', 600, 'Women''s Care', 'lazz-051'),
    ('PREGNOTREND  Cap', 8340, 'Women''s Care', 'lazz-052'),
    ('VWASH 100 ML Toiletries', 550.00, 'Women''s Care', 'lazz-053'),
    ('WHISPER MAXI NIGHT 15 pcs Toiletries', 580, 'Women''s Care', 'lazz-054'),
    ('NORIX 1.5 MG PILL', 70, 'Women''s Care', 'lazz-055'),
    ('OROSTAR PLUS 250 ML Mouth Wash', 150.45, 'Dental & Oral Care', 'lazz-056'),
    ('SENSODYNE FRESH MINT 150 GM Toiletries', 370, 'Dental & Oral Care', 'lazz-057'),
    ('ORAL-C 125ML Mouth Wash', 75, 'Dental & Oral Care', 'lazz-058'),
    ('OROCLEAN COOLMINT 250ml Mouth Wash', 140, 'Dental & Oral Care', 'lazz-059'),
    ('MEDI PLUS DS 140 GM Toiletries', 135, 'Dental & Oral Care', 'lazz-060'),
    ('LEVEMIR FLEXPEN 3 ML INSULIN', 1600, 'Diabetic Care', 'lazz-061'),
    ('NOVOMIX 30 PENFILL 3 ML INSULIN', 720, 'Diabetic Care', 'lazz-062'),
    ('INSULATARD PENFILL 100 IU 3 ML INSULIN', 460, 'Diabetic Care', 'lazz-063'),
    ('AMARYL 4 MG Tab', 21.06, 'Diabetic Care', 'lazz-064'),
    ('GLIPITA M 50/500  Tab', 16, 'Diabetic Care', 'lazz-065'),
    ('NeoCell Collagen Peptides + Vitamin C & Bioti...', 2610.00, 'Supplements & Vitamins', 'lazz-066'),
    ('PEDIASURE  VANILLA 1 KG FOOD', 2900, 'Supplements & Vitamins', 'lazz-067'),
    ('ALLAH SHAFI 1 KG 250 GM FOOD', 425, 'Supplements & Vitamins', 'lazz-068'),
    ('TIFFANY DELUXE TOFFEE  600 GM FOOD', 1195, 'Supplements & Vitamins', 'lazz-069'),
    ('NIDO 3 PLUS 350GM FOOD', 520, 'Supplements & Vitamins', 'lazz-070'),
    ('KODOMO BABY TOOTH PASTE GRAPE 80 GM Toiletrie...', 200, 'Baby Products', 'lazz-071'),
    ('KODOMO BABY HAIR & BODY WASH 200 ML Toiletrie...', 590, 'Baby Products', 'lazz-072'),
    ('NEOCARE SMALL 50 PCS Toiletries', 977, 'Baby Products', 'lazz-073'),
    ('LACTOGEN 1-TIN 400 GM FOOD (TOILETRIES)', 675, 'Baby Products', 'lazz-074'),
    ('KODOMO BABY SHAMPOO GENTLE 100 ML Toiletries', 370, 'Baby Products', 'lazz-075');
DECLARE @base int;
SELECT @base=ISNULL(MAX(pID),0) FROM dbo.mProduct WITH (UPDLOCK,HOLDLOCK);
INSERT INTO dbo.mProduct (pID,pName,Price,CatalogCategory,ImageKey)
SELECT @base + ROW_NUMBER() OVER (ORDER BY s.ImageKey), s.ProductName, s.Price, s.Category, s.ImageKey
FROM @seed s WHERE NOT EXISTS (SELECT 1 FROM dbo.mProduct p WHERE p.pName=s.ProductName);
UPDATE p SET CatalogCategory=s.Category, ImageKey=s.ImageKey
FROM dbo.mProduct p JOIN @seed s ON p.pName=s.ProductName;
COMMIT TRANSACTION;
