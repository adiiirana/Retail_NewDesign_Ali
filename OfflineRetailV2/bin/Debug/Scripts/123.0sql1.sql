USE Retail2020DB
GO

--========================== Consignor ledger (sale earn + payments) ========================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorLedger')
BEGIN
	CREATE TABLE [dbo].[ConsignorLedger](
		[ID] [int] IDENTITY(1,1) NOT NULL,
		[ConsignorID] [int] NOT NULL,
		[EntryType] [char](1) NOT NULL, -- S = sale earn, P = payment
		[Amount] [numeric](18, 3) NOT NULL CONSTRAINT [DF_ConsignorLedger_Amount] DEFAULT ((0)),
		[ItemID] [int] NULL,
		[InvoiceNo] [int] NULL,
		[TransactionNo] [int] NULL,
		[TenderName] [nvarchar](50) NULL,
		[Notes] [nvarchar](250) NULL,
		[CreatedBy] [int] NULL,
		[CreatedOn] [datetime] NULL CONSTRAINT [DF_ConsignorLedger_CreatedOn] DEFAULT (GETDATE()),
		CONSTRAINT [PK_ConsignorLedger] PRIMARY KEY CLUSTERED ([ID] ASC)
	)
	PRINT 'Table [ConsignorLedger] created.'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM sys.indexes WHERE name = 'IX_ConsignorLedger_ConsignorID' AND object_id = OBJECT_ID('dbo.ConsignorLedger')
)
BEGIN
	CREATE NONCLUSTERED INDEX [IX_ConsignorLedger_ConsignorID] ON [dbo].[ConsignorLedger]([ConsignorID] ASC)
END
GO

-- Backfill sale earn rows from existing consigned Item lines not yet in ledger
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorLedger')
AND EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Item' AND COLUMN_NAME = 'ConsignorAmount')
BEGIN
	INSERT INTO ConsignorLedger (ConsignorID, EntryType, Amount, ItemID, InvoiceNo, TransactionNo, Notes, CreatedOn)
	SELECT
		i.ConsignorID,
		'S',
		ISNULL(i.ConsignorAmount, 0),
		i.ID,
		i.InvoiceNo,
		inv.TransactionNo,
		N'Backfill from sale',
		ISNULL(i.CreatedOn, GETDATE())
	FROM Item i
	INNER JOIN Invoice inv ON inv.ID = i.InvoiceNo
	WHERE i.ConsignorID IS NOT NULL AND i.ConsignorID > 0
	  AND ISNULL(i.ConsignorAmount, 0) > 0
	  AND ISNULL(i.ProductType, '') <> 'N'
	  AND NOT EXISTS (
			SELECT 1 FROM ConsignorLedger cl
			WHERE cl.EntryType = 'S' AND cl.ItemID = i.ID
	  )
	PRINT 'ConsignorLedger sale earn backfill complete.'
END
GO
