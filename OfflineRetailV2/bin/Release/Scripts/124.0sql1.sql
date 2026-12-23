USE Retail2020DB
GO

--========================== Consignor fixed space / shelf rental ========================
-- RetailSpace          : shop spaces (shelf, cabinet, rack, display ...)
-- ConsignorSpaceRental : allocation of a space to a consignor with rent + billing period
-- ConsignorLedger      : EntryType 'R' = rental charge (consignor owes shop)
--                        Open balance (shop owes consignor) = SUM(S) - SUM(P) - SUM(R)
--                        A negative open balance means the consignor owes the shop (arrears).

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'RetailSpace')
BEGIN
	CREATE TABLE [dbo].[RetailSpace](
		[ID] [int] IDENTITY(1,1) NOT NULL,
		[SpaceCode] [nvarchar](30) NOT NULL,
		[SpaceName] [nvarchar](60) NOT NULL,
		[SpaceType] [nvarchar](30) NULL, -- Shelf, Cabinet, Rack, Display, Other
		[LocationNotes] [nvarchar](250) NULL,
		[DefaultMonthlyRent] [numeric](18, 3) NOT NULL CONSTRAINT [DF_RetailSpace_DefaultMonthlyRent] DEFAULT ((0)),
		[IsActive] [char](1) NOT NULL CONSTRAINT [DF_RetailSpace_IsActive] DEFAULT ('Y'),
		[CreatedBy] [int] NULL,
		[CreatedOn] [datetime] NULL CONSTRAINT [DF_RetailSpace_CreatedOn] DEFAULT (GETDATE()),
		[LastChangedBy] [int] NULL,
		[LastChangedOn] [datetime] NULL CONSTRAINT [DF_RetailSpace_LastChangedOn] DEFAULT (GETDATE()),
		CONSTRAINT [PK_RetailSpace] PRIMARY KEY CLUSTERED ([ID] ASC),
		CONSTRAINT [UQ_RetailSpace_SpaceCode] UNIQUE NONCLUSTERED ([SpaceCode] ASC)
	)
	PRINT 'Table [RetailSpace] created.'
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorSpaceRental')
BEGIN
	CREATE TABLE [dbo].[ConsignorSpaceRental](
		[ID] [int] IDENTITY(1,1) NOT NULL,
		[ConsignorID] [int] NOT NULL, -- logical FK to Consignor.ID
		[RetailSpaceID] [int] NOT NULL, -- logical FK to RetailSpace.ID
		[RentAmount] [numeric](18, 3) NOT NULL CONSTRAINT [DF_ConsignorSpaceRental_RentAmount] DEFAULT ((0)), -- rent per billing period
		[BillingPeriod] [char](1) NOT NULL CONSTRAINT [DF_ConsignorSpaceRental_BillingPeriod] DEFAULT ('M'), -- D=daily, W=weekly, M=monthly, Q=quarterly, Y=yearly
		[StartDate] [datetime] NOT NULL,
		[EndDate] [datetime] NULL,
		[NextDueDate] [datetime] NULL,
		[Status] [char](1) NOT NULL CONSTRAINT [DF_ConsignorSpaceRental_Status] DEFAULT ('A'), -- A=active, E=ended, S=suspended
		[Notes] [nvarchar](250) NULL,
		[CreatedBy] [int] NULL,
		[CreatedOn] [datetime] NULL CONSTRAINT [DF_ConsignorSpaceRental_CreatedOn] DEFAULT (GETDATE()),
		[LastChangedBy] [int] NULL,
		[LastChangedOn] [datetime] NULL CONSTRAINT [DF_ConsignorSpaceRental_LastChangedOn] DEFAULT (GETDATE()),
		CONSTRAINT [PK_ConsignorSpaceRental] PRIMARY KEY CLUSTERED ([ID] ASC)
	)
	PRINT 'Table [ConsignorSpaceRental] created.'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM sys.indexes WHERE name = 'IX_ConsignorSpaceRental_ConsignorID' AND object_id = OBJECT_ID('dbo.ConsignorSpaceRental')
)
BEGIN
	CREATE NONCLUSTERED INDEX [IX_ConsignorSpaceRental_ConsignorID] ON [dbo].[ConsignorSpaceRental]([ConsignorID] ASC)
END
GO

IF NOT EXISTS (
	SELECT 1 FROM sys.indexes WHERE name = 'IX_ConsignorSpaceRental_RetailSpaceID' AND object_id = OBJECT_ID('dbo.ConsignorSpaceRental')
)
BEGIN
	CREATE NONCLUSTERED INDEX [IX_ConsignorSpaceRental_RetailSpaceID] ON [dbo].[ConsignorSpaceRental]([RetailSpaceID] ASC)
END
GO

--========================== ConsignorLedger: rental charge link columns ========================

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorLedger')
AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'RentalID')
BEGIN
	ALTER TABLE [dbo].[ConsignorLedger] ADD [RentalID] [int] NULL -- ConsignorSpaceRental.ID for EntryType 'R'
	PRINT 'Column [RentalID] added to [ConsignorLedger].'
END
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorLedger')
AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ConsignorLedger' AND COLUMN_NAME = 'DueDate')
BEGIN
	ALTER TABLE [dbo].[ConsignorLedger] ADD [DueDate] [datetime] NULL -- rent due date for EntryType 'R'
	PRINT 'Column [DueDate] added to [ConsignorLedger].'
END
GO

-- Document the EntryType values on the ledger column (idempotent)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ConsignorLedger')
BEGIN
	IF EXISTS (
		SELECT 1 FROM sys.extended_properties
		WHERE major_id = OBJECT_ID('dbo.ConsignorLedger') AND name = 'MS_Description'
		  AND minor_id = (SELECT column_id FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ConsignorLedger') AND name = 'EntryType')
	)
		EXEC sys.sp_updateextendedproperty @name = N'MS_Description',
			@value = N'S = sale earn (shop owes consignor), P = payout to consignor, R = space rental charge (consignor owes shop). Open balance = SUM(S) - SUM(P) - SUM(R)',
			@level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ConsignorLedger',
			@level2type = N'COLUMN', @level2name = N'EntryType'
	ELSE
		EXEC sys.sp_addextendedproperty @name = N'MS_Description',
			@value = N'S = sale earn (shop owes consignor), P = payout to consignor, R = space rental charge (consignor owes shop). Open balance = SUM(S) - SUM(P) - SUM(R)',
			@level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ConsignorLedger',
			@level2type = N'COLUMN', @level2name = N'EntryType'
END
GO
