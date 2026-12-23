USE Retail2020DB
GO

--========================== X/Z closeout: consigned lines count store commission only ========================

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CloseoutReportMain' AND COLUMN_NAME = 'ConsignorPayable'
)
BEGIN
	ALTER TABLE [dbo].[CloseoutReportMain]
	ADD [ConsignorPayable] NUMERIC(18, 3) NULL CONSTRAINT [DF_CloseoutReportMain_ConsignorPayable] DEFAULT ((0))
	PRINT 'Column [ConsignorPayable] added to [CloseoutReportMain].'
END
GO

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CentralExportCloseoutReportMain'
)
AND NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'CentralExportCloseoutReportMain' AND COLUMN_NAME = 'ConsignorPayable'
)
BEGIN
	ALTER TABLE [dbo].[CentralExportCloseoutReportMain]
	ADD [ConsignorPayable] NUMERIC(18, 3) NULL CONSTRAINT [DF_CentralExportCloseoutReportMain_ConsignorPayable] DEFAULT ((0))
	PRINT 'Column [ConsignorPayable] added to [CentralExportCloseoutReportMain].'
END
GO

-- Adjust ProductSales / ProductTx / ProductNTx after sp_CloseoutReportHeader, and set ConsignorPayable.
-- Safer than rewriting the full header SP; X and Z both call this after header.
IF OBJECT_ID('dbo.sp_CloseoutAdjustConsignment', 'P') IS NOT NULL
	DROP PROCEDURE dbo.sp_CloseoutAdjustConsignment
GO

CREATE PROCEDURE [dbo].[sp_CloseoutAdjustConsignment]
	@tax_inclusive	CHAR(1),
	@CloseoutType	CHAR(1),
	@CloseoutID		INT,
	@Terminal		NVARCHAR(50),
	@Sync			CHAR(1)
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @FullNet		NUMERIC(18,3)
	DECLARE @StoreComm		NUMERIC(18,3)
	DECLARE @Payable		NUMERIC(18,3)
	DECLARE @FullNetTx		NUMERIC(18,3)
	DECLARE @StoreCommTx	NUMERIC(18,3)
	DECLARE @FullNetNTx		NUMERIC(18,3)
	DECLARE @StoreCommNTx	NUMERIC(18,3)
	DECLARE @Overcount		NUMERIC(18,3)
	DECLARE @OvercountTx	NUMERIC(18,3)
	DECLARE @OvercountNTx	NUMERIC(18,3)

	SET @FullNet = 0
	SET @StoreComm = 0
	SET @Payable = 0
	SET @FullNetTx = 0
	SET @StoreCommTx = 0
	SET @FullNetNTx = 0
	SET @StoreCommNTx = 0

	;WITH ConsLines AS (
		SELECT
			i.Price, i.Qty, i.Discount, i.TaxIncludeRate, i.Taxable1, i.Taxable2, i.Taxable3, i.FSTender,
			i.ConsignorID, i.ConsignorCommissionRate, i.ConsignorCommissionAmount, i.ConsignorAmount,
			CASE WHEN @tax_inclusive = 'Y'
				THEN ISNULL(i.TaxIncludeRate, 0) * ISNULL(i.Qty, 0)
				ELSE (ISNULL(i.Price, 0) * ISNULL(i.Qty, 0)) - ISNULL(i.Discount, 0)
			END AS LineNet
		FROM item i
		INNER JOIN invoice inv ON i.InvoiceNo = inv.ID
		INNER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		  AND ISNULL(i.Tagged, '') <> 'X'
		  AND t.TransType = 1
		  AND i.ConsignorID IS NOT NULL AND i.ConsignorID > 0
		  AND i.ProductType NOT IN ('A','G','I','O','C','Z','H','S','B')
		  AND NOT (i.ProductType = 'X' AND i.ProductID = 111 AND i.SKU IN ('MGC','PGC','DGC','PLGC'))
		  AND (
				(@CloseoutType IN ('E','T') AND t.CloseOutID = @CloseoutID)
			 OR (@CloseoutType = 'C' AND t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID = @CloseoutID))
			  )
	),
	Calc AS (
		SELECT
			LineNet,
			CASE
				WHEN ISNULL(ConsignorCommissionAmount, 0) <> 0 THEN ConsignorCommissionAmount
				ELSE ROUND(LineNet * ISNULL(ConsignorCommissionRate, 0) / 100.0, 3)
			END AS StoreComm,
			CASE
				WHEN ISNULL(ConsignorAmount, 0) <> 0 THEN ConsignorAmount
				ELSE LineNet - CASE
					WHEN ISNULL(ConsignorCommissionAmount, 0) <> 0 THEN ConsignorCommissionAmount
					ELSE ROUND(LineNet * ISNULL(ConsignorCommissionRate, 0) / 100.0, 3)
				END
			END AS Payable,
			CASE WHEN (Taxable1 = 'Y' OR Taxable2 = 'Y' OR Taxable3 = 'Y') AND ISNULL(FSTender, 'N') = 'N' THEN 1 ELSE 0 END AS IsTaxed
		FROM ConsLines
	)
	SELECT
		@FullNet = ISNULL(SUM(LineNet), 0),
		@StoreComm = ISNULL(SUM(StoreComm), 0),
		@Payable = ISNULL(SUM(Payable), 0),
		@FullNetTx = ISNULL(SUM(CASE WHEN IsTaxed = 1 THEN LineNet ELSE 0 END), 0),
		@StoreCommTx = ISNULL(SUM(CASE WHEN IsTaxed = 1 THEN StoreComm ELSE 0 END), 0),
		@FullNetNTx = ISNULL(SUM(CASE WHEN IsTaxed = 0 THEN LineNet ELSE 0 END), 0),
		@StoreCommNTx = ISNULL(SUM(CASE WHEN IsTaxed = 0 THEN StoreComm ELSE 0 END), 0)
	FROM Calc

	SET @Overcount = @FullNet - @StoreComm
	SET @OvercountTx = @FullNetTx - @StoreCommTx
	SET @OvercountNTx = @FullNetNTx - @StoreCommNTx
	IF @Overcount < 0 SET @Overcount = 0
	IF @OvercountTx < 0 SET @OvercountTx = 0
	IF @OvercountNTx < 0 SET @OvercountNTx = 0

	UPDATE CloseoutReportMain
	SET ProductSales = ISNULL(ProductSales, 0) - @Overcount,
		ProductTx = ISNULL(ProductTx, 0) - @OvercountTx,
		ProductNTx = ISNULL(ProductNTx, 0) - @OvercountNTx,
		ConsignorPayable = @Payable
	WHERE ReportTerminalName = @Terminal

	IF @Sync = 'Y' AND EXISTS (
		SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CentralExportCloseoutReportMain'
	)
	BEGIN
		UPDATE CentralExportCloseoutReportMain
		SET ProductSales = ISNULL(ProductSales, 0) - @Overcount,
			ProductTx = ISNULL(ProductTx, 0) - @OvercountTx,
			ProductNTx = ISNULL(ProductNTx, 0) - @OvercountNTx,
			ConsignorPayable = @Payable
		WHERE CloseoutID = @CloseoutID
	END
END
GO

--========================== Sales by department: consigned = store commission ========================
IF OBJECT_ID('dbo.sp_CloseoutSalesByDept', 'P') IS NOT NULL
	DROP PROCEDURE dbo.sp_CloseoutSalesByDept
GO

CREATE PROCEDURE [dbo].[sp_CloseoutSalesByDept]
	@tax_inclusive	CHAR(1),
	@CloseoutType	CHAR(1),
	@CloseoutID		INT,
	@Terminal		NVARCHAR(50),
	@Sync			CHAR(1)
	WITH RECOMPILE
AS
DECLARE @LocalCloseoutType	CHAR(1)
DECLARE @LocalCloseoutID	INT
DECLARE @LocalTerminal		NVARCHAR(50)
DECLARE @DID				INT
DECLARE @DeptID				NVARCHAR(10)
DECLARE @DeptDesc			NVARCHAR(40)
DECLARE @amt				NUMERIC(18,3)
DECLARE @amtI				NUMERIC(18,3)
DECLARE @SD					DATETIME
DECLARE @ED					DATETIME
DECLARE @Notes				NVARCHAR(100)
DECLARE @CT					CHAR(1)
DECLARE @NS					INT
DECLARE @count1				INT
DECLARE @count2				INT
DECLARE @EmpID				NVARCHAR(12)
DECLARE @CTeml				NVARCHAR(50)
DECLARE @EmpName			NVARCHAR(50)
DECLARE @TransactionCnt		INT

BEGIN
	SET @LocalCloseoutType = @CloseoutType
	SET @LocalCloseoutID = @CloseoutID
	SET @LocalTerminal = @Terminal

	DELETE FROM CloseOutSalesDept WHERE ReportTerminalName = @LocalTerminal

	SELECT @CT = c.CloseoutType, @SD = c.StartDatetime, @ED = ISNULL(c.EndDatetime, GETDATE()), @Notes = c.Notes,
		@EmpID = ISNULL(e.EmployeeID, 'ADMIN'), @CTeml = c.TerminalName, @TransactionCnt = c.TransactionCnt,
		@EmpName = e.FirstName + ' ' + e.LastName
	FROM closeout c
	LEFT OUTER JOIN employee e ON e.ID = c.CreatedBy
	WHERE c.ID = @LocalCloseoutID

	IF @LocalCloseoutType = 'E' OR @LocalCloseoutType = 'T'
	BEGIN
		SELECT @count1 = COUNT(inv.ID)
		FROM invoice inv
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE t.CloseOutID = @LocalCloseoutID AND inv.LayawayNo = 0 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)

		SELECT @count2 = COUNT(inv.ID)
		FROM invoice inv
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE t.CloseOutID = @LocalCloseoutID AND inv.LayawayNo > 0 AND t.TransType = 4
			AND inv.Status = 3 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)

		SET @NS = @count1 + @count2

		DECLARE sc38 CURSOR FOR
		SELECT i.DepartmentID, d.DepartmentID, d.Description,
			SUM(
				CASE
					WHEN i.ConsignorID IS NOT NULL AND i.ConsignorID > 0 THEN
						CASE
							WHEN ISNULL(i.ConsignorCommissionAmount, 0) <> 0 THEN i.ConsignorCommissionAmount
							ELSE ROUND(((ISNULL(i.Price,0)*ISNULL(i.Qty,0))-ISNULL(i.Discount,0)) * ISNULL(i.ConsignorCommissionRate,0) / 100.0, 3)
						END
					ELSE (ISNULL(i.Price,0)*ISNULL(i.Qty,0)) - ISNULL(i.Discount,0)
				END
			) AS salesamt,
			SUM(
				CASE
					WHEN i.ConsignorID IS NOT NULL AND i.ConsignorID > 0 THEN
						CASE
							WHEN ISNULL(i.ConsignorCommissionAmount, 0) <> 0 THEN i.ConsignorCommissionAmount
							ELSE ROUND((ISNULL(i.TaxIncludeRate,0)*ISNULL(i.Qty,0)) * ISNULL(i.ConsignorCommissionRate,0) / 100.0, 3)
						END
					ELSE ISNULL(i.TaxIncludeRate,0)*ISNULL(i.Qty,0)
				END
			) AS salesamt1
		FROM item i
		LEFT OUTER JOIN invoice inv ON i.InvoiceNo = inv.ID
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		LEFT OUTER JOIN dept d ON d.ID = i.DepartmentID
		WHERE t.CloseOutID = @LocalCloseoutID AND i.ServiceType = 'Sales'
			AND i.ProductType NOT IN ('A','G','C','X','Z','H') AND i.DepartmentID > 0
			AND ((inv.LayawayNo = 0) OR (inv.LayawayNo = 0 AND inv.Status = 3 AND t.TransType = 4))
			AND ISNULL(i.Tagged,'') <> 'X' AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		GROUP BY i.DepartmentID, d.DepartmentID, d.Description
		ORDER BY d.DepartmentID

		OPEN sc38
		FETCH NEXT FROM sc38 INTO @DID, @DeptID, @DeptDesc, @amt, @amtI
		WHILE @@FETCH_STATUS = 0
		BEGIN
			IF @tax_inclusive = 'N'
			BEGIN
				INSERT INTO CloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
					CloseoutType, Notes, NoOfSales, EmpID, TerminalName, ReportTerminalName)
				VALUES (@DeptID, @DeptDesc, @amt, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @LocalTerminal)

				IF @Sync = 'Y'
					INSERT INTO CentralExportCloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
						CloseoutType, Notes, NoOfSales, EmpID, TerminalName, EmpName)
					VALUES (@DeptID, @DeptDesc, @amt, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @EmpName)
			END
			IF @tax_inclusive = 'Y'
			BEGIN
				INSERT INTO CloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
					CloseoutType, Notes, NoOfSales, EmpID, TerminalName, ReportTerminalName)
				VALUES (@DeptID, @DeptDesc, @amtI, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @LocalTerminal)

				IF @Sync = 'Y'
					INSERT INTO CentralExportCloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
						CloseoutType, Notes, NoOfSales, EmpID, TerminalName, EmpName)
					VALUES (@DeptID, @DeptDesc, @amtI, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @EmpName)
			END
			FETCH NEXT FROM sc38 INTO @DID, @DeptID, @DeptDesc, @amt, @amtI
		END
		CLOSE sc38
		DEALLOCATE sc38
	END

	IF @LocalCloseoutType = 'C'
	BEGIN
		SELECT @count1 = COUNT(inv.ID)
		FROM invoice inv
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID = @LocalCloseoutID)
			AND inv.LayawayNo = 0 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)

		SELECT @count2 = COUNT(inv.ID)
		FROM invoice inv
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		WHERE t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID = @LocalCloseoutID)
			AND inv.LayawayNo > 0 AND t.TransType = 4 AND inv.Status = 3
			AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)

		SET @NS = @count1 + @count2

		DECLARE csc38 CURSOR FOR
		SELECT i.DepartmentID, d.DepartmentID, d.Description,
			SUM(
				CASE
					WHEN i.ConsignorID IS NOT NULL AND i.ConsignorID > 0 THEN
						CASE
							WHEN ISNULL(i.ConsignorCommissionAmount, 0) <> 0 THEN i.ConsignorCommissionAmount
							ELSE ROUND(((ISNULL(i.Price,0)*ISNULL(i.Qty,0))-ISNULL(i.Discount,0)) * ISNULL(i.ConsignorCommissionRate,0) / 100.0, 3)
						END
					ELSE (ISNULL(i.Price,0)*ISNULL(i.Qty,0)) - ISNULL(i.Discount,0)
				END
			) AS salesamt,
			SUM(
				CASE
					WHEN i.ConsignorID IS NOT NULL AND i.ConsignorID > 0 THEN
						CASE
							WHEN ISNULL(i.ConsignorCommissionAmount, 0) <> 0 THEN i.ConsignorCommissionAmount
							ELSE ROUND((ISNULL(i.TaxIncludeRate,0)*ISNULL(i.Qty,0)) * ISNULL(i.ConsignorCommissionRate,0) / 100.0, 3)
						END
					ELSE ISNULL(i.TaxIncludeRate,0)*ISNULL(i.Qty,0)
				END
			) AS salesamt1
		FROM item i
		LEFT OUTER JOIN invoice inv ON i.InvoiceNo = inv.ID
		LEFT OUTER JOIN trans t ON t.ID = inv.TransactionNo
		LEFT OUTER JOIN dept d ON d.ID = i.DepartmentID
		WHERE t.CloseOutID IN (SELECT cls.ID FROM closeout cls WHERE cls.ConsolidatedID = @LocalCloseoutID)
			AND i.ServiceType = 'Sales'
			AND i.ProductType NOT IN ('A','G','C','X','Z','H') AND i.DepartmentID > 0
			AND ((inv.LayawayNo = 0) OR (inv.LayawayNo = 0 AND inv.Status = 3 AND t.TransType = 4))
			AND ISNULL(i.Tagged,'') <> 'X' AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		GROUP BY i.DepartmentID, d.DepartmentID, d.Description
		ORDER BY d.DepartmentID

		OPEN csc38
		FETCH NEXT FROM csc38 INTO @DID, @DeptID, @DeptDesc, @amt, @amtI
		WHILE @@FETCH_STATUS = 0
		BEGIN
			IF @tax_inclusive = 'N'
			BEGIN
				INSERT INTO CloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
					CloseoutType, Notes, NoOfSales, EmpID, TerminalName, ReportTerminalName)
				VALUES (@DeptID, @DeptDesc, @amt, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @LocalTerminal)

				IF @Sync = 'Y'
					INSERT INTO CentralExportCloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
						CloseoutType, Notes, NoOfSales, EmpID, TerminalName, EmpName)
					VALUES (@DeptID, @DeptDesc, @amt, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @EmpName)
			END
			IF @tax_inclusive = 'Y'
			BEGIN
				INSERT INTO CloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
					CloseoutType, Notes, NoOfSales, EmpID, TerminalName, ReportTerminalName)
				VALUES (@DeptID, @DeptDesc, @amtI, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @LocalTerminal)

				IF @Sync = 'Y'
					INSERT INTO CentralExportCloseOutSalesDept(DeptID, DeptDesc, SalesAmount, CloseoutID, StartDateTime, EndDateTime,
						CloseoutType, Notes, NoOfSales, EmpID, TerminalName, EmpName)
					VALUES (@DeptID, @DeptDesc, @amtI, @LocalCloseoutID, @SD, @ED, @CT, @Notes, @NS, @EmpID, @CTeml, @EmpName)
			END
			FETCH NEXT FROM csc38 INTO @DID, @DeptID, @DeptDesc, @amt, @amtI
		END
		CLOSE csc38
		DEALLOCATE csc38
	END
END
GO

--========================== Sales by hour: consigned = store commission ========================
IF OBJECT_ID('dbo.sp_CloseoutSalesByHour', 'P') IS NOT NULL
	DROP PROCEDURE dbo.sp_CloseoutSalesByHour
GO

CREATE PROCEDURE [dbo].[sp_CloseoutSalesByHour]
	@tax_inclusive	CHAR(1),
	@CloseoutType	CHAR(1),
	@CloseoutID		INT,
	@Terminal		NVARCHAR(50),
	@Sync			CHAR(1)
	WITH RECOMPILE
AS
DECLARE @LocalCloseoutType CHAR(1), @LocalCloseoutID INT, @LocalTerminal NVARCHAR(50)
DECLARE @PType CHAR(1), @Pr NUMERIC(18,3), @NPr NUMERIC(18,3), @Qty NUMERIC(18,3), @Disc NUMERIC(18,3), @tiPr NUMERIC(15,3)
DECLARE @T1 CHAR(1), @T2 CHAR(1), @T3 CHAR(1), @RetrnItm NUMERIC(18,3), @LayNo INT, @Status INT, @TransType INT
DECLARE @InvNo INT, @TranNo INT, @hour INT, @SaleAmt NUMERIC(18,3)
DECLARE @ConsID INT, @ConsRate NUMERIC(18,3), @ConsComm NUMERIC(18,3)
DECLARE @hour0 NUMERIC(18,3), @hour1 NUMERIC(18,3), @hour2 NUMERIC(18,3), @hour3 NUMERIC(18,3), @hour4 NUMERIC(18,3), @hour5 NUMERIC(18,3)
DECLARE @hour6 NUMERIC(18,3), @hour7 NUMERIC(18,3), @hour8 NUMERIC(18,3), @hour9 NUMERIC(18,3), @hour10 NUMERIC(18,3), @hour11 NUMERIC(18,3)
DECLARE @hour12 NUMERIC(18,3), @hour13 NUMERIC(18,3), @hour14 NUMERIC(18,3), @hour15 NUMERIC(18,3), @hour16 NUMERIC(18,3), @hour17 NUMERIC(18,3)
DECLARE @hour18 NUMERIC(18,3), @hour19 NUMERIC(18,3), @hour20 NUMERIC(18,3), @hour21 NUMERIC(18,3), @hour22 NUMERIC(18,3), @hour23 NUMERIC(18,3)
DECLARE @SD DATETIME, @ED DATETIME, @Notes VARCHAR(100), @CT CHAR(1), @NS INT, @count1 INT, @count2 INT
DECLARE @EmpID VARCHAR(12), @CTeml VARCHAR(50), @countvoid INT, @EmpName NVARCHAR(50)
BEGIN
	SET @LocalCloseoutType = @CloseoutType; SET @LocalCloseoutID = @CloseoutID; SET @LocalTerminal = @Terminal
	DELETE FROM CloseOutSalesHour WHERE ReportTerminalName = @LocalTerminal
	SET @hour0=0; SET @hour1=0; SET @hour2=0; SET @hour3=0; SET @hour4=0; SET @hour5=0; SET @hour6=0; SET @hour7=0
	SET @hour8=0; SET @hour9=0; SET @hour10=0; SET @hour11=0; SET @hour12=0; SET @hour13=0; SET @hour14=0; SET @hour15=0
	SET @hour16=0; SET @hour17=0; SET @hour18=0; SET @hour19=0; SET @hour20=0; SET @hour21=0; SET @hour22=0; SET @hour23=0

	SELECT @CT=c.CloseoutType, @SD=c.StartDatetime, @ED=ISNULL(c.EndDatetime,GETDATE()), @Notes=c.Notes,
		@EmpID=ISNULL(e.EmployeeID,'ADMIN'), @CTeml=c.TerminalName, @EmpName=e.FirstName + ' ' + e.LastName
	FROM closeout c LEFT OUTER JOIN employee e ON e.ID = c.CreatedBy WHERE c.ID = @LocalCloseoutID

	IF @LocalCloseoutType IN ('E','T')
	BEGIN
		SELECT @count1 = COUNT(inv.ID) FROM invoice inv LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID=@LocalCloseoutID AND inv.LayawayNo=0 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		SELECT @count2 = COUNT(inv.ID) FROM invoice inv LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID=@LocalCloseoutID AND inv.LayawayNo>0 AND t.TransType=4 AND inv.Status=3 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		SET @NS = @count1 + @count2

		DECLARE sc1 CURSOR FOR
		SELECT inv.ID, t.ID, i.TaxIncludeRate, i.ProductType, i.Price, i.NormalPrice, i.Qty, i.Discount,
			i.Taxable1, i.Taxable2, i.Taxable3, i.ReturnedItemCnt, inv.Status, inv.LayawayNo, t.TransType,
			{ fn HOUR(t.TransDate) } AS thour, i.ConsignorID, i.ConsignorCommissionRate, i.ConsignorCommissionAmount
		FROM item i
		LEFT OUTER JOIN invoice inv ON i.InvoiceNo=inv.ID
		LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID=@LocalCloseoutID AND i.ServiceType='Sales'
			AND i.ProductType NOT IN ('A','G','C','X','Z','H')
			AND ((inv.LayawayNo=0) OR (inv.LayawayNo=0 AND inv.Status=3 AND t.TransType=4))
			AND ISNULL(i.Tagged,'')<>'X'
		ORDER BY thour

		OPEN sc1
		FETCH NEXT FROM sc1 INTO @InvNo,@TranNo,@tiPr,@PType,@Pr,@NPr,@Qty,@Disc,@T1,@T2,@T3,@RetrnItm,@Status,@LayNo,@TransType,@hour,@ConsID,@ConsRate,@ConsComm
		WHILE @@FETCH_STATUS = 0
		BEGIN
			SET @countvoid = 0
			SELECT @countvoid = COUNT(*) FROM VoidInv WHERE InvoiceNo = @InvNo
			IF @countvoid = 0
			BEGIN
				IF @tax_inclusive = 'N' SET @SaleAmt = (@Pr*@Qty) - @Disc
				ELSE SET @SaleAmt = (@tiPr*@Qty)
				IF @ConsID IS NOT NULL AND @ConsID > 0
				BEGIN
					IF ISNULL(@ConsComm, 0) <> 0 SET @SaleAmt = @ConsComm
					ELSE SET @SaleAmt = ROUND(@SaleAmt * ISNULL(@ConsRate,0) / 100.0, 3)
				END
				IF @hour=0 SET @hour0=@hour0+@SaleAmt
				IF @hour=1 SET @hour1=@hour1+@SaleAmt
				IF @hour=2 SET @hour2=@hour2+@SaleAmt
				IF @hour=3 SET @hour3=@hour3+@SaleAmt
				IF @hour=4 SET @hour4=@hour4+@SaleAmt
				IF @hour=5 SET @hour5=@hour5+@SaleAmt
				IF @hour=6 SET @hour6=@hour6+@SaleAmt
				IF @hour=7 SET @hour7=@hour7+@SaleAmt
				IF @hour=8 SET @hour8=@hour8+@SaleAmt
				IF @hour=9 SET @hour9=@hour9+@SaleAmt
				IF @hour=10 SET @hour10=@hour10+@SaleAmt
				IF @hour=11 SET @hour11=@hour11+@SaleAmt
				IF @hour=12 SET @hour12=@hour12+@SaleAmt
				IF @hour=13 SET @hour13=@hour13+@SaleAmt
				IF @hour=14 SET @hour14=@hour14+@SaleAmt
				IF @hour=15 SET @hour15=@hour15+@SaleAmt
				IF @hour=16 SET @hour16=@hour16+@SaleAmt
				IF @hour=17 SET @hour17=@hour17+@SaleAmt
				IF @hour=18 SET @hour18=@hour18+@SaleAmt
				IF @hour=19 SET @hour19=@hour19+@SaleAmt
				IF @hour=20 SET @hour20=@hour20+@SaleAmt
				IF @hour=21 SET @hour21=@hour21+@SaleAmt
				IF @hour=22 SET @hour22=@hour22+@SaleAmt
				IF @hour=23 SET @hour23=@hour23+@SaleAmt
			END
			FETCH NEXT FROM sc1 INTO @InvNo,@TranNo,@tiPr,@PType,@Pr,@NPr,@Qty,@Disc,@T1,@T2,@T3,@RetrnItm,@Status,@LayNo,@TransType,@hour,@ConsID,@ConsRate,@ConsComm
		END
		CLOSE sc1; DEALLOCATE sc1
	END

	IF @LocalCloseoutType = 'C'
	BEGIN
		SELECT @count1 = COUNT(inv.ID) FROM invoice inv LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID=@LocalCloseoutID) AND inv.LayawayNo=0 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		SELECT @count2 = COUNT(inv.ID) FROM invoice inv LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID IN (SELECT c.ID FROM closeout c WHERE c.ConsolidatedID=@LocalCloseoutID) AND inv.LayawayNo>0 AND t.TransType=4 AND inv.Status=3 AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		SET @NS = @count1 + @count2

		DECLARE csc1 CURSOR FOR
		SELECT inv.ID, t.ID, i.TaxIncludeRate, i.ProductType, i.Price, i.NormalPrice, i.Qty, i.Discount,
			i.Taxable1, i.Taxable2, i.Taxable3, i.ReturnedItemCnt, inv.Status, inv.LayawayNo, t.TransType,
			{ fn HOUR(t.TransDate) } AS thour, i.ConsignorID, i.ConsignorCommissionRate, i.ConsignorCommissionAmount
		FROM item i
		LEFT OUTER JOIN invoice inv ON i.InvoiceNo=inv.ID
		LEFT OUTER JOIN trans t ON t.ID=inv.TransactionNo
		WHERE t.CloseOutID IN (SELECT cls.ID FROM closeout cls WHERE cls.ConsolidatedID=@LocalCloseoutID)
			AND i.ServiceType='Sales' AND i.ProductType NOT IN ('A','G','C','X','Z','H')
			AND ((inv.LayawayNo=0) OR (inv.LayawayNo=0 AND inv.Status=3 AND t.TransType=4))
			AND ISNULL(i.Tagged,'')<>'X' AND inv.ID NOT IN (SELECT InvoiceNo FROM VoidInv)
		ORDER BY thour

		OPEN csc1
		FETCH NEXT FROM csc1 INTO @InvNo,@TranNo,@tiPr,@PType,@Pr,@NPr,@Qty,@Disc,@T1,@T2,@T3,@RetrnItm,@Status,@LayNo,@TransType,@hour,@ConsID,@ConsRate,@ConsComm
		WHILE @@FETCH_STATUS = 0
		BEGIN
			SET @countvoid = 0
			SELECT @countvoid = COUNT(*) FROM VoidInv WHERE InvoiceNo = @InvNo
			IF @countvoid = 0
			BEGIN
				IF @tax_inclusive = 'N' SET @SaleAmt = (@Pr*@Qty) - @Disc
				ELSE SET @SaleAmt = (@tiPr*@Qty)
				IF @ConsID IS NOT NULL AND @ConsID > 0
				BEGIN
					IF ISNULL(@ConsComm, 0) <> 0 SET @SaleAmt = @ConsComm
					ELSE SET @SaleAmt = ROUND(@SaleAmt * ISNULL(@ConsRate,0) / 100.0, 3)
				END
				IF @hour=0 SET @hour0=@hour0+@SaleAmt
				IF @hour=1 SET @hour1=@hour1+@SaleAmt
				IF @hour=2 SET @hour2=@hour2+@SaleAmt
				IF @hour=3 SET @hour3=@hour3+@SaleAmt
				IF @hour=4 SET @hour4=@hour4+@SaleAmt
				IF @hour=5 SET @hour5=@hour5+@SaleAmt
				IF @hour=6 SET @hour6=@hour6+@SaleAmt
				IF @hour=7 SET @hour7=@hour7+@SaleAmt
				IF @hour=8 SET @hour8=@hour8+@SaleAmt
				IF @hour=9 SET @hour9=@hour9+@SaleAmt
				IF @hour=10 SET @hour10=@hour10+@SaleAmt
				IF @hour=11 SET @hour11=@hour11+@SaleAmt
				IF @hour=12 SET @hour12=@hour12+@SaleAmt
				IF @hour=13 SET @hour13=@hour13+@SaleAmt
				IF @hour=14 SET @hour14=@hour14+@SaleAmt
				IF @hour=15 SET @hour15=@hour15+@SaleAmt
				IF @hour=16 SET @hour16=@hour16+@SaleAmt
				IF @hour=17 SET @hour17=@hour17+@SaleAmt
				IF @hour=18 SET @hour18=@hour18+@SaleAmt
				IF @hour=19 SET @hour19=@hour19+@SaleAmt
				IF @hour=20 SET @hour20=@hour20+@SaleAmt
				IF @hour=21 SET @hour21=@hour21+@SaleAmt
				IF @hour=22 SET @hour22=@hour22+@SaleAmt
				IF @hour=23 SET @hour23=@hour23+@SaleAmt
			END
			FETCH NEXT FROM csc1 INTO @InvNo,@TranNo,@tiPr,@PType,@Pr,@NPr,@Qty,@Disc,@T1,@T2,@T3,@RetrnItm,@Status,@LayNo,@TransType,@hour,@ConsID,@ConsRate,@ConsComm
		END
		CLOSE csc1; DEALLOCATE csc1
	END

	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('12:00 M -   1:00 AM',@hour0,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 1:00 AM -  2:00 AM',@hour1,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 2:00 AM -  3:00 AM',@hour2,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 3:00 AM -  4:00 AM',@hour3,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 4:00 AM -  5:00 AM',@hour4,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 5:00 AM -  6:00 AM',@hour5,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 6:00 AM -  7:00 AM',@hour6,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 7:00 AM -  8:00 AM',@hour7,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 8:00 AM -  9:00 AM',@hour8,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 9:00 AM - 10:00 AM',@hour9,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('10:00 AM - 11:00 AM',@hour10,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('11:00 AM -  12:00 N',@hour11,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('12:00 N -   1:00 PM',@hour12,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 1:00 PM -  2:00 PM',@hour13,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 2:00 PM -  3:00 PM',@hour14,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 3:00 PM -  4:00 PM',@hour15,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 4:00 PM -  5:00 PM',@hour16,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 5:00 PM -  6:00 PM',@hour17,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 6:00 PM -  7:00 PM',@hour18,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 7:00 PM -  8:00 PM',@hour19,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 8:00 PM -  9:00 PM',@hour20,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES (' 9:00 PM - 10:00 PM',@hour21,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('10:00 PM - 11:00 PM',@hour22,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)
	INSERT INTO CloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,ReportTerminalName) VALUES ('11:00 PM -  12:00 M',@hour23,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@LocalTerminal)

	IF @Sync = 'Y'
	BEGIN
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('12:00 M -   1:00 AM',@hour0,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 1:00 AM -  2:00 AM',@hour1,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 2:00 AM -  3:00 AM',@hour2,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 3:00 AM -  4:00 AM',@hour3,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 4:00 AM -  5:00 AM',@hour4,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 5:00 AM -  6:00 AM',@hour5,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 6:00 AM -  7:00 AM',@hour6,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 7:00 AM -  8:00 AM',@hour7,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 8:00 AM -  9:00 AM',@hour8,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 9:00 AM - 10:00 AM',@hour9,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('10:00 AM - 11:00 AM',@hour10,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('11:00 AM -  12:00 N',@hour11,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('12:00 N -   1:00 PM',@hour12,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 1:00 PM -  2:00 PM',@hour13,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 2:00 PM -  3:00 PM',@hour14,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 3:00 PM -  4:00 PM',@hour15,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 4:00 PM -  5:00 PM',@hour16,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 5:00 PM -  6:00 PM',@hour17,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 6:00 PM -  7:00 PM',@hour18,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 7:00 PM -  8:00 PM',@hour19,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 8:00 PM -  9:00 PM',@hour20,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES (' 9:00 PM - 10:00 PM',@hour21,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('10:00 PM - 11:00 PM',@hour22,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
		INSERT INTO CentralExportCloseOutSalesHour(Timeinterval,SalesAmount,CloseoutID,StartDateTime,EndDateTime,CloseoutType,Notes,NoOfSales,EmpID,TerminalName,EmpName) VALUES ('11:00 PM -  12:00 M',@hour23,@LocalCloseoutID,@SD,@ED,@CT,@Notes,@NS,@EmpID,@CTeml,@EmpName)
	END
END
GO
