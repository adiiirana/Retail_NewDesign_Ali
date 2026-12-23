USE Retail2020DB
GO

--========================== Consigned products cannot Sell beyond Zero Stock ========================

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'product' AND COLUMN_NAME = 'ConsignorID'
)
AND EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'product' AND COLUMN_NAME = 'AllowZeroStock'
)
BEGIN
	UPDATE product
	SET AllowZeroStock = 'N'
	WHERE ISNULL(ConsignorID, 0) > 0
	  AND ISNULL(AllowZeroStock, 'N') = 'Y'

	PRINT 'AllowZeroStock cleared for consigned products.'
END
GO
