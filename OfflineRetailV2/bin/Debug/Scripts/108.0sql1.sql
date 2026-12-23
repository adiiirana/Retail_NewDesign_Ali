
/* 
    Loyalty columns for Customer / Tender
    Safe and idempotent migration.
    SQL Server 2012+
    No CouponNumber.
*/

SET NOCOUNT ON;

------------------------------------------------------------
-- CUSTOMER: LoyaltyPhoneNumber
------------------------------------------------------------

IF OBJECT_ID(N'dbo.Customer', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Customer', N'LoyaltyPhoneNumber') IS NULL
    BEGIN
        IF COL_LENGTH(N'dbo.Customer', N'Loyalty_Phone_Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.Loyalty_Phone_Number',
                N'LoyaltyPhoneNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Customer', N'Loyalty-Phone-Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.[Loyalty-Phone-Number]',
                N'LoyaltyPhoneNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Customer', N'Loyalty Phone Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.[Loyalty Phone Number]',
                N'LoyaltyPhoneNumber',
                N'COLUMN';
        END
        ELSE
        BEGIN
            ALTER TABLE dbo.Customer
            ADD LoyaltyPhoneNumber VARCHAR(50) NULL;
        END
    END
END
ELSE
BEGIN
    PRINT 'WARNING: dbo.Customer table does not exist. LoyaltyPhoneNumber skipped.';
END;

------------------------------------------------------------
-- CUSTOMER: LoyaltyNumber
------------------------------------------------------------

IF OBJECT_ID(N'dbo.Customer', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Customer', N'LoyaltyNumber') IS NULL
    BEGIN
        IF COL_LENGTH(N'dbo.Customer', N'Loyalty_Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.Loyalty_Number',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Customer', N'Loyalty-Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.[Loyalty-Number]',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Customer', N'Loyalty Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Customer.[Loyalty Number]',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE
        BEGIN
            ALTER TABLE dbo.Customer
            ADD LoyaltyNumber VARCHAR(50) NULL;
        END
    END
END
ELSE
BEGIN
    PRINT 'WARNING: dbo.Customer table does not exist. LoyaltyNumber skipped.';
END;

------------------------------------------------------------
-- TENDER: LoyaltyNumber
------------------------------------------------------------

IF OBJECT_ID(N'dbo.Tender', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Tender', N'LoyaltyNumber') IS NULL
    BEGIN
        IF COL_LENGTH(N'dbo.Tender', N'Loyalty_Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Tender.Loyalty_Number',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Tender', N'Loyalty-Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Tender.[Loyalty-Number]',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE IF COL_LENGTH(N'dbo.Tender', N'Loyalty Number') IS NOT NULL
        BEGIN
            EXEC sys.sp_rename
                N'dbo.Tender.[Loyalty Number]',
                N'LoyaltyNumber',
                N'COLUMN';
        END
        ELSE
        BEGIN
            ALTER TABLE dbo.Tender
            ADD LoyaltyNumber VARCHAR(50) NULL;
        END
    END
END
ELSE
BEGIN
    PRINT 'WARNING: dbo.Tender table does not exist. LoyaltyNumber skipped.';
END;

------------------------------------------------------------
-- VERIFICATION
------------------------------------------------------------

SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE
    (TABLE_NAME = 'Customer'
        AND COLUMN_NAME IN ('LoyaltyPhoneNumber', 'LoyaltyNumber'))
    OR
    (TABLE_NAME = 'Tender'
        AND COLUMN_NAME = 'LoyaltyNumber')
ORDER BY TABLE_NAME, COLUMN_NAME;

PRINT 'Loyalty column migration completed.';
