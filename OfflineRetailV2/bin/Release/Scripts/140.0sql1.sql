-- Invoice.CustomeInvoiceNo: the invoice number shown on screen, receipts and reports.
-- Invoice.ID stays the primary key. Existing invoices keep their ID as the shown number.
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'Invoice' AND COLUMN_NAME = 'CustomeInvoiceNo')
    ALTER TABLE Invoice ADD CustomeInvoiceNo VARCHAR(50) NULL
GO

UPDATE Invoice
SET CustomeInvoiceNo = CAST(ID AS VARCHAR(50))
WHERE CustomeInvoiceNo IS NULL OR LTRIM(RTRIM(CustomeInvoiceNo)) = ''
GO
