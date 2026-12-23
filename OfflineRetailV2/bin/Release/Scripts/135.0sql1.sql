-- ============================================
-- ProductVariant: Check and add missing columns
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'isPost')
    ALTER TABLE ProductVariant ADD isPost BIT NULL
    CONSTRAINT DF_ProductVariant_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE ProductVariant ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE ProductVariant ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE ProductVariant ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE ProductVariant ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ProductVariant' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE ProductVariant ADD UpdatedDate DATETIME NULL;
GO

-- ============================================
-- ItemVariant: Same structure
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'isPost')
    ALTER TABLE ItemVariant ADD isPost BIT NULL
    CONSTRAINT DF_ItemVariant_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE ItemVariant ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE ItemVariant ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE ItemVariant ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE ItemVariant ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ItemVariant' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE ItemVariant ADD UpdatedDate DATETIME NULL;
GO

-- ============================================
-- Consignor: Same structure
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'isPost')
    ALTER TABLE Consignor ADD isPost BIT NULL
    CONSTRAINT DF_Consignor_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE Consignor ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE Consignor ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE Consignor ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE Consignor ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE Consignor ADD UpdatedDate DATETIME NULL;
GO


-- Check whether the ID column exists; if not, add it
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'CloseOutReportMain' AND COLUMN_NAME = 'ID')
BEGIN
    ALTER TABLE CloseOutReportMain ADD ID INT NULL;
    PRINT 'CloseOutReportMain.ID column added';
END
ELSE
    PRINT 'CloseOutReportMain.ID already exists, no action needed';
GO
