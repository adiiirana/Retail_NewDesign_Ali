IF EXISTS (
	SELECT *
	FROM syscolumns
	WHERE ID = OBJECT_ID('[dbo].[Employee]')
	  AND NAME = 'EmployeeType'
)
BEGIN
	UPDATE [dbo].[Employee]
	SET [EmployeeType] = 'till'
	WHERE [EmployeeType] IS NULL OR LTRIM(RTRIM([EmployeeType])) = ''
END
GO