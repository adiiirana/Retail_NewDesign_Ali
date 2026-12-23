-- Product variants (separate from Matrix): sizes with their own sale price, cost, and stock.

IF OBJECT_ID('dbo.ProductVariant', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProductVariant](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [ProductID] [int] NOT NULL CONSTRAINT [DF_ProductVariant_ProductID] DEFAULT ((0)),
        [OptionName] [nvarchar](30) NULL,
        [VariantName] [nvarchar](50) NULL,
        [SalePrice] [float] NULL CONSTRAINT [DF_ProductVariant_SalePrice] DEFAULT ((0)),
        [Cost] [float] NULL CONSTRAINT [DF_ProductVariant_Cost] DEFAULT ((0)),
        [QtyOnHand] [float] NULL CONSTRAINT [DF_ProductVariant_QtyOnHand] DEFAULT ((0)),
        [DisplayOrder] [int] NULL CONSTRAINT [DF_ProductVariant_DisplayOrder] DEFAULT ((0)),
        [CreatedBy] [int] NULL CONSTRAINT [DF_ProductVariant_CreatedBy] DEFAULT ((0)),
        [CreatedOn] [datetime] NULL,
        [LastChangedBy] [int] NULL CONSTRAINT [DF_ProductVariant_LastChangedBy] DEFAULT ((0)),
        [LastChangedOn] [datetime] NULL,
        CONSTRAINT [PK_ProductVariant] PRIMARY KEY CLUSTERED ([ID] ASC)
    ) ON [PRIMARY];
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[ProductVariant]') AND name = N'IX_ProductVariant_ProductID')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ProductVariant_ProductID] ON [dbo].[ProductVariant] ([ProductID] ASC);
END
GO

IF OBJECT_ID('dbo.ItemVariant', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ItemVariant](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [ItemID] [int] NULL CONSTRAINT [DF_ItemVariant_ItemID] DEFAULT ((0)),
        [VariantID] [int] NULL CONSTRAINT [DF_ItemVariant_VariantID] DEFAULT ((0)),
        [OptionName] [nvarchar](30) NULL,
        [VariantName] [nvarchar](50) NULL,
        [CreatedBy] [int] NULL CONSTRAINT [DF_ItemVariant_CreatedBy] DEFAULT ((0)),
        [CreatedOn] [datetime] NULL,
        [LastChangedBy] [int] NULL CONSTRAINT [DF_ItemVariant_LastChangedBy] DEFAULT ((0)),
        [LastChangedOn] [datetime] NULL,
        CONSTRAINT [PK_ItemVariant] PRIMARY KEY CLUSTERED ([ID] ASC)
    ) ON [PRIMARY];
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[ItemVariant]') AND name = N'IX_ItemVariant_ItemID')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ItemVariant_ItemID] ON [dbo].[ItemVariant] ([ItemID] ASC);
END
GO

IF COL_LENGTH('dbo.Suspnded', 'VariantID') IS NULL
BEGIN
    ALTER TABLE [dbo].[Suspnded] ADD [VariantID] [int] NULL CONSTRAINT [DF_Suspnded_VariantID] DEFAULT ((0));
END
GO

IF COL_LENGTH('dbo.Suspnded', 'OptionName') IS NULL
BEGIN
    ALTER TABLE [dbo].[Suspnded] ADD [OptionName] [nvarchar](30) NULL;
END
GO

IF COL_LENGTH('dbo.Suspnded', 'VariantName') IS NULL
BEGIN
    ALTER TABLE [dbo].[Suspnded] ADD [VariantName] [nvarchar](50) NULL;
END
GO
