-- ============================================
-- RetailSpace: cloud sync columns
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'isPost')
    ALTER TABLE RetailSpace ADD isPost BIT NULL
    CONSTRAINT DF_RetailSpace_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE RetailSpace ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE RetailSpace ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE RetailSpace ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE RetailSpace ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'RetailSpace' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE RetailSpace ADD UpdatedDate DATETIME NULL;
GO

-- ============================================
-- ConsignorLedger: cloud sync columns
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'isPost')
    ALTER TABLE ConsignorLedger ADD isPost BIT NULL
    CONSTRAINT DF_ConsignorLedger_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE ConsignorLedger ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE ConsignorLedger ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE ConsignorLedger ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE ConsignorLedger ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE ConsignorLedger ADD UpdatedDate DATETIME NULL;
GO

-- ============================================
-- ConsignorSpaceRental: cloud sync columns
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'isPost')
    ALTER TABLE ConsignorSpaceRental ADD isPost BIT NULL
    CONSTRAINT DF_ConsignorSpaceRental_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE ConsignorSpaceRental ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE ConsignorSpaceRental ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE ConsignorSpaceRental ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE ConsignorSpaceRental ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'ConsignorSpaceRental' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE ConsignorSpaceRental ADD UpdatedDate DATETIME NULL;
GO
