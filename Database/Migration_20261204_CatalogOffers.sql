-- Add catalog presentation and demonstration offers. Existing product records are unchanged.
-- Match the seed by name because product IDs can differ between installations.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CatalogPresentation', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CatalogPresentation (
        ProductId int NOT NULL PRIMARY KEY,
        PackSize nvarchar(50) NULL,
        DiscountPercent decimal(5,2) NULL CHECK (DiscountPercent > 0 AND DiscountPercent < 100),
        OfferActive bit NOT NULL DEFAULT 0
    );
END;
COMMIT TRANSACTION;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @seed TABLE (ProductName nvarchar(150), PackSize nvarchar(50), DiscountPercent decimal(5,2));
INSERT INTO @seed VALUES
    (N'ORSALINE-N . Orsaline', NULL, NULL),
    (N'ORALON 30 G Gel', N'30 G', NULL),
    (N'FAMOTACK 50 ML PFS', N'50 ML', NULL),
    (N'DERMIN WHITFIELD JAYSONS 25 GM Ointment', N'25 GM', NULL),
    (N'KODOMO BABY HAIR AND BODY WASH 200 ML Toiletries', N'200 ML', NULL),
    (N'NEOCARE SMALL 50 PCS Toiletries', N'50 PCS', NULL),
    (N'KODOMO BABY TOOTH PASTE GRAPE 80 GM Toiletries', N'80 GM', NULL),
    (N'LACTOGEN 1-TIN 400 GM FOOD (TOILETRIES)', N'400 GM', NULL),
    (N'NAPADOL 325MG/37.5MG Tab', NULL, NULL),
    (N'NEUROCARE .. Tab', NULL, NULL),
    (N'ISPERGUL 120 MG Powder', NULL, NULL),
    (N'RAVU 100MG Cap', NULL, NULL),
    (N'GINTEX 500 MG Cap', NULL, NULL),
    (N'CORALCAL D 500MG/200IU Tab', NULL, NULL),
    (N'UROKIT PLUS 200ML Oral Solution', N'200 ML', NULL),
    (N'MONTAIR 10 MG Tab', NULL, NULL),
    (N'VALEX CR 500 MG Tab', NULL, NULL),
    (N'DORMICUM 7.5 MG Tab', NULL, NULL),
    (N'SYSTEAR 10ML Eye Drop', N'10 ML', NULL),
    (N'ARIPRA 10 MG Tab', NULL, NULL),
    (N'MIRAPRO 15 MG Tab', NULL, NULL),
    (N'TRIDYL 5 MG TABLET', NULL, NULL),
    (N'FIMOXYCLAV 625 MG Tab', NULL, NULL),
    (N'FLUCLOX 500 MG Cap', NULL, NULL),
    (N'FILFRESH 3 MG Tab', NULL, NULL),
    (N'PRONOR 5 MG Tab', NULL, NULL),
    (N'MELATRIN 30G Cream', N'30 G', NULL),
    (N'PERKINIL 5 MG Tab', NULL, NULL),
    (N'JOYTRIP 150 MG Tab', NULL, NULL),
    (N'HISTACIN 4 MG Tab', NULL, NULL),
    (N'RIBOSON 5 MG Tab', NULL, NULL),
    (N'VOLIGEL 50GM Gel', N'50 GM', NULL),
    (N'FAMOTACK  20 MG Tab', NULL, NULL),
    (N'CALBO JR  250 MG Tab', NULL, NULL),
    (N'ACE 500 Tab', NULL, NULL),
    (N'AMODIS 400 MG Tab', NULL, NULL),
    (N'GLYSUP 2.30 GM Suppository', N'2.30 GM', NULL),
    (N'NEBANOL PLUS 10 MG Ointment', NULL, NULL),
    (N'BURNA 25 GM Cream', N'25 GM', NULL),
    (N'FAMOTACK  50 ML PFS', N'50 ML', NULL),
    (N'VIODIN 1% 100 ML Mouth Wash', N'100 ML', NULL),
    (N'ANTAZOL 0.05% NASAL DROPS', NULL, NULL),
    (N'SECLO 20 MG Cap', NULL, NULL),
    (N'SAVLON  60 Cream', NULL, NULL),
    (N'V-PLEX 15 ML Drop', N'15 ML', NULL),
    (N'PERMIN  15 GM Cream', N'15 GM', NULL),
    (N'MILK OF MAGNESIA PLUS 120 ML Syrup', N'120 ML', NULL),
    (N'SOLAS  100 MG Tab', NULL, NULL),
    (N'BACK REST  TYNOR SURGICAL', NULL, 5),
    (N'LUMBER CORSET TYNOR  SIZE: S-M-L-XL-XXL SURGI...', NULL, 12),
    (N'WRIST SPLINT AMBIDEXTROUS SIZE: S-M-L-XL-XXL ...', NULL, NULL),
    (N'TAYLOR BRACE TYNOR  SURGICAL', NULL, NULL),
    (N'HOT WATER BAG ELECTRIC SURGICAL', NULL, 15),
    (N'BLOZIC 75GM SOAP', N'75 GM', 15),
    (N'NIVEA LIP BALM 10 GM Toiletries', N'10 GM', NULL),
    (N'HIMALAYA FACE WASH OIL CLEAR LEMON 100 ML FAC...', N'100 ML', NULL),
    (N'GM-TAR 75 ML SHAMPOO', N'75 ML', 12),
    (N'BIOGEL 30 GM Gel', N'30 GM', 10),
    (N'WOMENS HORLICKS 400G FOOD', N'400 G', NULL),
    (N'PREGNOTREND  Cap', NULL, 12),
    (N'VWASH 100 ML Toiletries', N'100 ML', NULL),
    (N'WHISPER MAXI NIGHT 15 pcs Toiletries', N'15 PCS', NULL),
    (N'NORIX 1.5 MG PILL', NULL, 8),
    (N'OROSTAR PLUS 250 ML Mouth Wash', N'250 ML', NULL),
    (N'SENSODYNE FRESH MINT 150 GM Toiletries', N'150 GM', NULL),
    (N'ORAL-C 125ML Mouth Wash', N'125 ML', 15),
    (N'OROCLEAN COOLMINT 250ml Mouth Wash', N'250 ML', 8),
    (N'MEDI PLUS DS 140 GM Toiletries', N'140 GM', 10),
    (N'LEVEMIR FLEXPEN 3 ML INSULIN', N'3 ML', NULL),
    (N'NOVOMIX 30 PENFILL 3 ML INSULIN', N'3 ML', NULL),
    (N'INSULATARD PENFILL 100 IU 3 ML INSULIN', N'3 ML', 15),
    (N'AMARYL 4 MG Tab', NULL, 8),
    (N'GLIPITA M 50/500  Tab', NULL, 5),
    (N'NeoCell Collagen Peptides + Vitamin C & Bioti...', NULL, 10),
    (N'PEDIASURE  VANILLA 1 KG FOOD', NULL, NULL),
    (N'ALLAH SHAFI 1 KG 250 GM FOOD', N'250 GM', 12),
    (N'TIFFANY DELUXE TOFFEE  600 GM FOOD', N'600 GM', NULL),
    (N'NIDO 3 PLUS 350GM FOOD', N'350 GM', 5),
    (N'KODOMO BABY TOOTH PASTE GRAPE 80 GM Toiletrie...', N'80 GM', 15),
    (N'KODOMO BABY HAIR & BODY WASH 200 ML Toiletrie...', N'200 ML', 12),
    (N'KODOMO BABY SHAMPOO GENTLE 100 ML Toiletries', N'100 ML', 10),
    (N'JUMPER PULSE OXIMETER   JPD-500 D DEVICE', NULL, 8),
    (N'OMRON BLOOD PRESSURE MONITOR  HME-7121J DEVIC...', NULL, NULL),
    (N'GLUCOLAB BLOOD GLUCOSE MONITORING DEVICE', NULL, 10),
    (N'ROSSMAX AIR MATTRESS  MODEL: AM30 DEVICE', NULL, NULL),
    (N'NIACIDE ADVANCE 30gm Gel', N'30 GM', NULL),
    (N'GM FOLIIFIX SERUM 50 G SERUM', N'50 G', 8),
    (N'SEALER 50GM Cream', N'50 GM', NULL),
    (N'LUMBER CORSET BELT OAC  SIZE: S-M-L-XL-XXL SU...', NULL, NULL),
    (N'NORET 28 Tab', NULL, 15),
    (N'UBICARE 60 MG Cap', NULL, NULL),
    (N'SENORA ULTRATHIN 8 PC Toiletries', NULL, 5),
    (N'BENOSTAR M- WASH 250 ML Mouth Wash', N'250 ML', 5),
    (N'GLIPITA M XR 500 MG TABLET', NULL, 10),
    (N'GENSULIN R 100 IU VIAL INSULIN', NULL, 12),
    (N'VIGLITA 50 MG Tab', NULL, NULL),
    (N'PURNAVA VITAMIN E FOOD', NULL, NULL),
    (N'SADURI 225ml Syrup', N'225 ML', NULL),
    (N'ALKULI 100 ML Syrup', N'100 ML', 8),
    (N'KODOMO BABY HAIR & BODY WASH 400 ML Toiletrie...', N'400 ML', 5),
    (N'SAVLON SOAP MEN 100 GM Toiletries', N'100 GM', NULL),
    (N'SAVLON SOAP M 100 GM Toiletries', N'100 GM', NULL),
    (N'SAVLON SOAP 100 GM Toiletries', N'100 GM', NULL);
-- Ambiguous names or IDs must be resolved manually before seeding.
IF EXISTS (SELECT p.pID FROM dbo.mProduct p WHERE p.pID IS NOT NULL GROUP BY p.pID HAVING COUNT(*) > 1)
    THROW 50000, 'Duplicate catalog IDs must be resolved before adding offers.', 1;
IF EXISTS (SELECT s.ProductName FROM @seed s JOIN dbo.mProduct p ON p.pName=s.ProductName GROUP BY s.ProductName HAVING COUNT(*) > 1)
    THROW 50000, 'Duplicate catalog names must be resolved before adding offers.', 1;
INSERT dbo.CatalogPresentation (ProductId,PackSize,DiscountPercent,OfferActive)
SELECT p.pID,s.PackSize,s.DiscountPercent,CASE WHEN s.DiscountPercent IS NULL THEN 0 ELSE 1 END
FROM @seed s JOIN dbo.mProduct p ON p.pName=s.ProductName
WHERE p.pID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CatalogPresentation d WHERE d.ProductId=p.pID);
COMMIT TRANSACTION;
