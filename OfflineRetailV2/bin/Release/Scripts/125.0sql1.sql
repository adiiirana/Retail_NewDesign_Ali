USE Retail2020DB
GO

--========================== Consignor provider-scoped stock tagging ========================
-- StockJournal.ConsignorID : consignor (provider) that owned the product line when the journal row was written
--                            (set for POS Sale / Return rows while consignment mode is active)

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'StockJournal')
AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StockJournal' AND COLUMN_NAME = 'ConsignorID')
BEGIN
	ALTER TABLE [dbo].[StockJournal] ADD [ConsignorID] [int] NULL -- logical FK to Consignor.ID
	PRINT 'Column [ConsignorID] added to [StockJournal].'
END
GO
