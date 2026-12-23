

-- isPost
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'isPost'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo]
        ADD [isPost] BIT NOT NULL CONSTRAINT [DF_TradeStoreInfo_isPost] DEFAULT (0);
END
GO

-- PostDate
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'PostDate'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo] ADD [PostDate] DATETIME NULL;
END
GO

-- isUpdated
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'isUpdated'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo]
        ADD [isUpdated] BIT NOT NULL CONSTRAINT [DF_TradeStoreInfo_isUpdated] DEFAULT (0);
END
GO

-- UpdatedDate
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'UpdatedDate'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo] ADD [UpdatedDate] DATETIME NULL;
END
GO

-- CloudId
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'CloudId'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo] ADD [CloudId] INT NULL;
END
GO

-- LastSyncDate
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TradeStoreInfo') AND name = N'LastSyncDate'
)
BEGIN
    ALTER TABLE [dbo].[TradeStoreInfo] ADD [LastSyncDate] DATETIME NULL;
END
GO