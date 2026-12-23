USE Retail2020DB
GO

--========================== Z/X closeout: consignor cash payout (Q) and rent cash (N) ========================

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CloseoutReportMain' AND COLUMN_NAME = 'ConsignorPayoutCash'
)
BEGIN
	ALTER TABLE [dbo].[CloseoutReportMain]
	ADD [ConsignorPayoutCash] NUMERIC(18, 3) NULL CONSTRAINT [DF_CloseoutReportMain_ConsignorPayoutCash] DEFAULT ((0))
	PRINT 'Column [ConsignorPayoutCash] added to [CloseoutReportMain].'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CloseoutReportMain' AND COLUMN_NAME = 'ConsignorRentCash'
)
BEGIN
	ALTER TABLE [dbo].[CloseoutReportMain]
	ADD [ConsignorRentCash] NUMERIC(18, 3) NULL CONSTRAINT [DF_CloseoutReportMain_ConsignorRentCash] DEFAULT ((0))
	PRINT 'Column [ConsignorRentCash] added to [CloseoutReportMain].'
END
GO

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CentralExportCloseoutReportMain'
)
AND NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CentralExportCloseoutReportMain' AND COLUMN_NAME = 'ConsignorPayoutCash'
)
BEGIN
	ALTER TABLE [dbo].[CentralExportCloseoutReportMain]
	ADD [ConsignorPayoutCash] NUMERIC(18, 3) NULL CONSTRAINT [DF_CentralExportCloseoutReportMain_ConsignorPayoutCash] DEFAULT ((0))
	PRINT 'Column [ConsignorPayoutCash] added to [CentralExportCloseoutReportMain].'
END
GO

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CentralExportCloseoutReportMain'
)
AND NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CentralExportCloseoutReportMain' AND COLUMN_NAME = 'ConsignorRentCash'
)
BEGIN
	ALTER TABLE [dbo].[CentralExportCloseoutReportMain]
	ADD [ConsignorRentCash] NUMERIC(18, 3) NULL CONSTRAINT [DF_CentralExportCloseoutReportMain_ConsignorRentCash] DEFAULT ((0))
	PRINT 'Column [ConsignorRentCash] added to [CentralExportCloseoutReportMain].'
END
GO

-- After sp_CloseoutReportHeader: set ConsignorPayoutCash / ConsignorRentCash and remove Q/N from ProductSales.
IF OBJECT_ID('dbo.sp_CloseoutAdjustConsignorCash', 'P') IS NOT NULL
	DROP PROCEDURE dbo.sp_CloseoutAdjustConsignorCash
GO

CREATE PROCEDURE [dbo].[sp_CloseoutAdjustConsignorCash]
	@tax_inclusive	CHAR(1),
	@CloseoutType	CHAR(1),
	@CloseoutID		INT,
	@Terminal		NVARCHAR(50),
	@Sync			CHAR(1)
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @PayoutCash		NUMERIC(18,3)
	DECLARE @RentCash		NUMERIC(18,3)
	DECLARE @SalesDelta		NUMERIC(18,3)
	DECLARE @SalesDeltaTx	NUMERIC(18,3)
	DECLARE @SalesDeltaNTx	NUMERIC(18,3)

	SET @PayoutCash = 0
	SET @RentCash = 0
	SET @SalesDelta = 0
	SET @SalesDeltaTx = 0
	SET @SalesDeltaNTx = 0

	;WITH CashLines AS (
		SELECT
			i.ProductType,
			CASE WHEN @tax_inclusive = 'Y'
				THEN ISNULL(i.TaxIncludeRate, 0) * ISNULL(i.Qty, 0)
				ELSE (ISNULL(i.Price, 0) * ISNULL(i.Qty, 0)) - ISNULL(i.Discount, 0)
			END AS LineNet,
			CASE WHEN (i.Taxable1 = 'Y' OR i.Taxable2 = 'Y' OR i.Taxable3 = 'Y') AND ISNULL(i.FSTender, 'N') = 'N' THEN 1 ELSE 0 END AS IsTaxed
		FROM item i
		INNER JOIN invoice inv ON i.InvoiceNo = inv.ID
		INNER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		  AND ISNULL(i.Tagged, '') <> 'X'
		  AND t.TransType = 1
		  AND i.ProductType IN ('Q', 'N')
		  AND (
				(@CloseoutType IN ('E','T') AND t.CloseOutID = @CloseoutID)
			 OR (@CloseoutType = 'C' AND t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID = @CloseoutID))
			  )
	)
	SELECT
		@PayoutCash = ISNULL(SUM(CASE WHEN ProductType = 'Q' THEN ABS(LineNet) ELSE 0 END), 0),
		@RentCash = ISNULL(SUM(CASE WHEN ProductType = 'N' THEN ABS(LineNet) ELSE 0 END), 0),
		-- Subtract Q/N line nets from ProductSales so merchandise totals exclude them
		@SalesDelta = ISNULL(SUM(LineNet), 0),
		@SalesDeltaTx = ISNULL(SUM(CASE WHEN IsTaxed = 1 THEN LineNet ELSE 0 END), 0),
		@SalesDeltaNTx = ISNULL(SUM(CASE WHEN IsTaxed = 0 THEN LineNet ELSE 0 END), 0)
	FROM CashLines

	UPDATE CloseoutReportMain
	SET ProductSales = ISNULL(ProductSales, 0) - @SalesDelta,
		ProductTx = ISNULL(ProductTx, 0) - @SalesDeltaTx,
		ProductNTx = ISNULL(ProductNTx, 0) - @SalesDeltaNTx,
		ConsignorPayoutCash = @PayoutCash,
		ConsignorRentCash = @RentCash
	WHERE ReportTerminalName = @Terminal

	IF @Sync = 'Y' AND EXISTS (
		SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CentralExportCloseoutReportMain'
	)
	BEGIN
		UPDATE CentralExportCloseoutReportMain
		SET ProductSales = ISNULL(ProductSales, 0) - @SalesDelta,
			ProductTx = ISNULL(ProductTx, 0) - @SalesDeltaTx,
			ProductNTx = ISNULL(ProductNTx, 0) - @SalesDeltaNTx,
			ConsignorPayoutCash = @PayoutCash,
			ConsignorRentCash = @RentCash
		WHERE CloseoutID = @CloseoutID
	END
END
GO
