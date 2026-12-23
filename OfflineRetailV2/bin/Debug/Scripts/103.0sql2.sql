-- Employee.EmployeeType - distinguish cloud vs till employees
UPDATE [dbo].[Employee]
SET [EmployeeType] = 'till'
WHERE [EmployeeType] IS NULL OR LTRIM(RTRIM([EmployeeType])) = ''
GO
