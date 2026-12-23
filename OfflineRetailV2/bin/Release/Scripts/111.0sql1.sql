
/* Setup.SubTotalWithQty
   0 = Hide quantity beside Sub Total
   1 = Show X and total quantity
*/

IF OBJECT_ID(N'dbo.Setup', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Setup', N'SubTotalWithQty') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Setup]
        ADD [SubTotalWithQty] INT NOT NULL
            CONSTRAINT [DF_Setup_SubTotalWithQty]
            DEFAULT (0);
    END
END
GO
