USE Retail2020DB
GO

--========================== Closeout: include consignor cash rent (N) in Other Sales ========================
-- Rent cash lines are removed from ProductSales by sp_CloseoutAdjustConsignorCash; also add them to OtherSales
-- so the receipt "Other Sales" line reflects received space rent.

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
	DECLARE @RentCashTx		NUMERIC(18,3)
	DECLARE @RentCashNTx	NUMERIC(18,3)
	DECLARE @SalesDelta		NUMERIC(18,3)
	DECLARE @SalesDeltaTx	NUMERIC(18,3)
	DECLARE @SalesDeltaNTx	NUMERIC(18,3)

	SET @PayoutCash = 0
	SET @RentCash = 0
	SET @RentCashTx = 0
	SET @RentCashNTx = 0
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
		@RentCashTx = ISNULL(SUM(CASE WHEN ProductType = 'N' AND IsTaxed = 1 THEN ABS(LineNet) ELSE 0 END), 0),
		@RentCashNTx = ISNULL(SUM(CASE WHEN ProductType = 'N' AND IsTaxed = 0 THEN ABS(LineNet) ELSE 0 END), 0),
		-- Subtract Q/N line nets from ProductSales so merchandise totals exclude them
		@SalesDelta = ISNULL(SUM(LineNet), 0),
		@SalesDeltaTx = ISNULL(SUM(CASE WHEN IsTaxed = 1 THEN LineNet ELSE 0 END), 0),
		@SalesDeltaNTx = ISNULL(SUM(CASE WHEN IsTaxed = 0 THEN LineNet ELSE 0 END), 0)
	FROM CashLines

	UPDATE CloseoutReportMain
	SET ProductSales = ISNULL(ProductSales, 0) - @SalesDelta,
		ProductTx = ISNULL(ProductTx, 0) - @SalesDeltaTx,
		ProductNTx = ISNULL(ProductNTx, 0) - @SalesDeltaNTx,
		OtherSales = ISNULL(OtherSales, 0) + @RentCash,
		OtherTx = ISNULL(OtherTx, 0) + @RentCashTx,
		OtherNTx = ISNULL(OtherNTx, 0) + @RentCashNTx,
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
			OtherSales = ISNULL(OtherSales, 0) + @RentCash,
			OtherTx = ISNULL(OtherTx, 0) + @RentCashTx,
			OtherNTx = ISNULL(OtherNTx, 0) + @RentCashNTx,
			ConsignorPayoutCash = @PayoutCash,
			ConsignorRentCash = @RentCash
		WHERE CloseoutID = @CloseoutID
	END
END
GO
