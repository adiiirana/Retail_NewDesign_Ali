-- 139: Setup.CustomInvoiceNo: 0 = custom invoice number off, 1 = on (General Settings > POS)

IF COL_LENGTH('dbo.Setup', 'CustomInvoiceNo') IS NULL
BEGIN
    ALTER TABLE [dbo].[Setup]
    ADD [CustomInvoiceNo] INT NOT NULL
        CONSTRAINT [DF_Setup_CustomInvoiceNo] DEFAULT (0);
END
GO
