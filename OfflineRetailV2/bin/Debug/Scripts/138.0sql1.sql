-- 138: SumUp integration - all database changes in one script
-- (same changes as update scripts 128-134 and 136; safe to run more than once).
-- Tables: SumUpInfo (SumUp settings per user), SumUpPayment (amounts posted to SumUp).

-- ==================== from 128.0sql1.sql ====================
-- SumUp card reader integration settings (General Settings > SumUp tab)

IF OBJECT_ID('dbo.SumUpInfo', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SumUpInfo](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [IsActive] [char](1) NOT NULL CONSTRAINT [DF_SumUpInfo_IsActive] DEFAULT ('N'),
        [ApiKey] [nvarchar](200) NOT NULL CONSTRAINT [DF_SumUpInfo_ApiKey] DEFAULT (''),
        [MerchantCode] [nvarchar](50) NOT NULL CONSTRAINT [DF_SumUpInfo_MerchantCode] DEFAULT (''),
        [AffiliateKey] [nvarchar](200) NOT NULL CONSTRAINT [DF_SumUpInfo_AffiliateKey] DEFAULT (''),
        [AppId] [nvarchar](100) NOT NULL CONSTRAINT [DF_SumUpInfo_AppId] DEFAULT (''),
        [Currency] [nvarchar](3) NOT NULL CONSTRAINT [DF_SumUpInfo_Currency] DEFAULT ('GBP'),
        [ReaderId] [nvarchar](64) NOT NULL CONSTRAINT [DF_SumUpInfo_ReaderId] DEFAULT (''),
        [ReaderName] [nvarchar](100) NOT NULL CONSTRAINT [DF_SumUpInfo_ReaderName] DEFAULT (''),
        CONSTRAINT [PK_SumUpInfo] PRIMARY KEY CLUSTERED ([ID] ASC)
    )
END
GO

-- ==================== from 129.0sql1.sql ====================
-- SumUpInfo: keep SumUp settings per XEPOS user

IF COL_LENGTH('dbo.SumUpInfo', 'UserID') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpInfo]
    ADD [UserID] [int] NOT NULL
        CONSTRAINT [DF_SumUpInfo_UserID] DEFAULT (0);
END
GO

-- ==================== from 130.0sql1.sql ====================
-- SumUpPayment: log of sales amounts posted to SumUp (listed in General Settings > SumUp Transactions)

IF OBJECT_ID('dbo.SumUpPayment', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SumUpPayment](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [UserID] [int] NOT NULL CONSTRAINT [DF_SumUpPayment_UserID] DEFAULT (0),
        [InvoiceNo] [int] NOT NULL CONSTRAINT [DF_SumUpPayment_InvoiceNo] DEFAULT (0),
        [CheckoutReference] [nvarchar](64) NOT NULL CONSTRAINT [DF_SumUpPayment_Ref] DEFAULT (''),
        [CheckoutId] [nvarchar](64) NOT NULL CONSTRAINT [DF_SumUpPayment_CheckoutId] DEFAULT (''),
        [Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_SumUpPayment_Amount] DEFAULT (0),
        [Currency] [nvarchar](3) NOT NULL CONSTRAINT [DF_SumUpPayment_Currency] DEFAULT ('GBP'),
        [Status] [nvarchar](20) NOT NULL CONSTRAINT [DF_SumUpPayment_Status] DEFAULT ('PENDING'),
        [TransactionCode] [nvarchar](40) NOT NULL CONSTRAINT [DF_SumUpPayment_TxnCode] DEFAULT (''),
        [ErrorMessage] [nvarchar](400) NOT NULL CONSTRAINT [DF_SumUpPayment_Error] DEFAULT (''),
        [CreatedOn] [datetime] NOT NULL CONSTRAINT [DF_SumUpPayment_CreatedOn] DEFAULT (GETDATE()),
        CONSTRAINT [PK_SumUpPayment] PRIMARY KEY CLUSTERED ([ID] ASC)
    )
END
GO

-- ==================== from 131.0sql1.sql ====================
-- SumUpPayment.PayUrl: SumUp hosted payment page for the checkout

IF COL_LENGTH('dbo.SumUpPayment', 'PayUrl') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpPayment]
    ADD [PayUrl] [nvarchar](400) NOT NULL
        CONSTRAINT [DF_SumUpPayment_PayUrl] DEFAULT ('');
END
GO

-- ==================== from 132.0sql1.sql ====================
-- SumUpPayment: payment method (CHECKOUT / READER) and reader transaction id

IF COL_LENGTH('dbo.SumUpPayment', 'Method') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpPayment]
    ADD [Method] [nvarchar](20) NOT NULL
        CONSTRAINT [DF_SumUpPayment_Method] DEFAULT ('CHECKOUT');
END
GO

IF COL_LENGTH('dbo.SumUpPayment', 'ClientTransactionId') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpPayment]
    ADD [ClientTransactionId] [nvarchar](64) NOT NULL
        CONSTRAINT [DF_SumUpPayment_ClientTxnId] DEFAULT ('');
END
GO

-- ==================== from 133.0sql1.sql ====================
-- SumUpInfo: which payment methods are used for SumUp posts (card details form / Solo card reader)

IF COL_LENGTH('dbo.SumUpInfo', 'UseCardForm') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpInfo]
    ADD [UseCardForm] [char](1) NOT NULL
        CONSTRAINT [DF_SumUpInfo_UseCardForm] DEFAULT ('Y');
END
GO

IF COL_LENGTH('dbo.SumUpInfo', 'UseSoloReader') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpInfo]
    ADD [UseSoloReader] [char](1) NOT NULL
        CONSTRAINT [DF_SumUpInfo_UseSoloReader] DEFAULT ('Y');
END
GO

-- ==================== from 134.0sql1.sql ====================
-- SumUpInfo.PairingCode: last pairing code entered for the SumUp Solo reader

IF COL_LENGTH('dbo.SumUpInfo', 'PairingCode') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpInfo]
    ADD [PairingCode] [nvarchar](20) NOT NULL
        CONSTRAINT [DF_SumUpInfo_PairingCode] DEFAULT ('');
END
GO

-- ==================== from 136.0sql1.sql ====================
-- ============================================
-- SumUpInfo
-- ============================================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'isPost')
    ALTER TABLE SumUpInfo ADD isPost BIT NULL
    CONSTRAINT DF_SumUpInfo_isPost DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'CloudId')
    ALTER TABLE SumUpInfo ADD CloudId INT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'isUpdated')
    ALTER TABLE SumUpInfo ADD isUpdated BIT NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'LastSyncDate')
    ALTER TABLE SumUpInfo ADD LastSyncDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'PostDate')
    ALTER TABLE SumUpInfo ADD PostDate DATETIME NULL;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'SumUpInfo' AND COLUMN_NAME = 'UpdatedDate')
    ALTER TABLE SumUpInfo ADD UpdatedDate DATETIME NULL;
GO

