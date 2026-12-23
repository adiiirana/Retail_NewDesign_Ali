USE Retail2020DB
GO

--========================== Consignor type: Person (P) or Company (C) ========================

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'ConsignorType'
)
BEGIN
	ALTER TABLE [dbo].[Consignor]
	ADD [ConsignorType] CHAR(1) NULL
	PRINT 'Column [ConsignorType] added to [Consignor].'
END
GO

UPDATE [dbo].[Consignor]
SET [ConsignorType] = 'C'
WHERE [ConsignorType] IS NULL OR LTRIM(RTRIM([ConsignorType])) = '' OR [ConsignorType] NOT IN ('P','C')
GO

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Consignor' AND COLUMN_NAME = 'ConsignorType'
	  AND IS_NULLABLE = 'YES'
)
BEGIN
	ALTER TABLE [dbo].[Consignor]
	ALTER COLUMN [ConsignorType] CHAR(1) NOT NULL
END
GO

IF NOT EXISTS (
	SELECT 1 FROM sys.default_constraints
	WHERE name = 'DF_Consignor_ConsignorType' AND parent_object_id = OBJECT_ID('dbo.Consignor')
)
BEGIN
	ALTER TABLE [dbo].[Consignor]
	ADD CONSTRAINT [DF_Consignor_ConsignorType] DEFAULT ('C') FOR [ConsignorType]
END
GO
