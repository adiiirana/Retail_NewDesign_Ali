USE Retail2020DB
GO

--========================== Consignment features default OFF ========================

IF EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Setup' AND COLUMN_NAME = 'IsConsignmentActive'
)
BEGIN
	DECLARE @dfName NVARCHAR(200)
	SELECT @dfName = dc.name
	FROM sys.default_constraints dc
	INNER JOIN sys.columns c ON c.default_object_id = dc.object_id
	WHERE dc.parent_object_id = OBJECT_ID('dbo.Setup')
	  AND c.name = 'IsConsignmentActive'

	IF @dfName IS NOT NULL
		EXEC('ALTER TABLE [dbo].[Setup] DROP CONSTRAINT [' + @dfName + ']')

	ALTER TABLE [dbo].[Setup]
	ADD CONSTRAINT [DF_Setup_IsConsignmentActive] DEFAULT ((0)) FOR [IsConsignmentActive]

	UPDATE [dbo].[Setup] SET [IsConsignmentActive] = 0

	PRINT 'IsConsignmentActive default set to 0 and existing Setup rows updated.'
END
GO
