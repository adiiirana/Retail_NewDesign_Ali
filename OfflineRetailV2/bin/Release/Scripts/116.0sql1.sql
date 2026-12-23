USE Retail2020DB
GO

--========================== Consignor master ========================
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Consignor')
BEGIN
	CREATE TABLE [dbo].[Consignor](
		[ID] [int] IDENTITY(1,1) NOT NULL,
		[ConsignorID] [nvarchar](30) NOT NULL,
		[Name] [nvarchar](60) NOT NULL,
		[AccountNo] [nvarchar](30) NULL,
		[Contact] [nvarchar](60) NULL,
		[Address1] [nvarchar](60) NULL,
		[Address2] [nvarchar](60) NULL,
		[City] [nvarchar](30) NULL,
		[State] [nvarchar](20) NULL,
		[Country] [nvarchar](30) NULL,
		[Zip] [nvarchar](12) NULL,
		[Fax] [nvarchar](20) NULL,
		[Phone] [nvarchar](20) NULL,
		[EMail] [nvarchar](60) NULL,
		[Notes] [nvarchar](250) NULL,
		[CommissionPercent] [numeric](15, 3) NOT NULL CONSTRAINT [DF_Consignor_CommissionPercent] DEFAULT ((0)),
		[IsActive] [char](1) NOT NULL CONSTRAINT [DF_Consignor_IsActive] DEFAULT ('Y'),
		[CreatedBy] [int] NULL,
		[CreatedOn] [datetime] NULL,
		[LastChangedBy] [int] NULL,
		[LastChangedOn] [datetime] NULL,
		CONSTRAINT [PK_Consignor] PRIMARY KEY CLUSTERED ([ID] ASC)
	)
	PRINT 'Table [Consignor] created.'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM sys.indexes WHERE name = 'IX_Consignor_ConsignorID' AND object_id = OBJECT_ID('dbo.Consignor')
)
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX [IX_Consignor_ConsignorID] ON [dbo].[Consignor]([ConsignorID] ASC)
END
GO

--========================== Product consignor assignment ========================
IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Product' AND COLUMN_NAME = 'ConsignorID'
)
BEGIN
	ALTER TABLE [dbo].[Product]
	ADD [ConsignorID] INT NULL
	PRINT 'Column [ConsignorID] added to [Product].'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Product' AND COLUMN_NAME = 'ConsignorCommissionPercent'
)
BEGIN
	ALTER TABLE [dbo].[Product]
	ADD [ConsignorCommissionPercent] NUMERIC(15, 3) NULL
	PRINT 'Column [ConsignorCommissionPercent] added to [Product].'
END
GO

--========================== Item sale-line snapshot ========================
IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Item' AND COLUMN_NAME = 'ConsignorID'
)
BEGIN
	ALTER TABLE [dbo].[Item]
	ADD [ConsignorID] INT NULL
	PRINT 'Column [ConsignorID] added to [Item].'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Item' AND COLUMN_NAME = 'ConsignorCommissionRate'
)
BEGIN
	ALTER TABLE [dbo].[Item]
	ADD [ConsignorCommissionRate] NUMERIC(15, 3) NULL CONSTRAINT [DF_Item_ConsignorCommissionRate] DEFAULT ((0))
	PRINT 'Column [ConsignorCommissionRate] added to [Item].'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Item' AND COLUMN_NAME = 'ConsignorCommissionAmount'
)
BEGIN
	ALTER TABLE [dbo].[Item]
	ADD [ConsignorCommissionAmount] NUMERIC(15, 3) NULL CONSTRAINT [DF_Item_ConsignorCommissionAmount] DEFAULT ((0))
	PRINT 'Column [ConsignorCommissionAmount] added to [Item].'
END
GO

IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Item' AND COLUMN_NAME = 'ConsignorAmount'
)
BEGIN
	ALTER TABLE [dbo].[Item]
	ADD [ConsignorAmount] NUMERIC(15, 3) NULL CONSTRAINT [DF_Item_ConsignorAmount] DEFAULT ((0))
	PRINT 'Column [ConsignorAmount] added to [Item].'
END
GO

--========================== Feature toggle ========================
IF NOT EXISTS (
	SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Setup' AND COLUMN_NAME = 'IsConsignmentActive'
)
BEGIN
	ALTER TABLE [dbo].[Setup]
	ADD [IsConsignmentActive] INT NOT NULL CONSTRAINT [DF_Setup_IsConsignmentActive] DEFAULT ((1))
	PRINT 'Column [IsConsignmentActive] added to [Setup].'
END
GO

--========================== Security permissions ========================
DECLARE @slcount INT
DECLARE @gid INT

SELECT @slcount = COUNT(*) FROM securitypermission WHERE SecurityCode = '1cs'
IF @slcount = 0
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (550, 1, 'View', '1cs', 'Consignors Screen', GETDATE())

	DECLARE c_cs CURSOR FOR SELECT ID FROM SecurityGroup
	OPEN c_cs
	FETCH NEXT FROM c_cs INTO @gid
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '1cs', 'Y', 0, GETDATE(), 0, GETDATE())
		FETCH NEXT FROM c_cs INTO @gid
	END
	CLOSE c_cs
	DEALLOCATE c_cs
END
GO

DECLARE @slcount INT
DECLARE @gid INT

SELECT @slcount = COUNT(*) FROM securitypermission WHERE SecurityCode = '46a'
IF @slcount = 0
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (551, 46, 'Consignor', '46a', 'Add a New Consignor Record', GETDATE())
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (552, 46, 'Consignor', '46b', 'Edit an Existing Consignor Record', GETDATE())
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (553, 46, 'Consignor', '46c', 'Delete a Consignor Record', GETDATE())
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (554, 46, 'Consignor', '46d', 'Print Consignor Record', GETDATE())

	DECLARE c_cs2 CURSOR FOR SELECT ID FROM SecurityGroup
	OPEN c_cs2
	FETCH NEXT FROM c_cs2 INTO @gid
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '46a', 'Y', 0, GETDATE(), 0, GETDATE())
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '46b', 'Y', 0, GETDATE(), 0, GETDATE())
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '46c', 'Y', 0, GETDATE(), 0, GETDATE())
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '46d', 'Y', 0, GETDATE(), 0, GETDATE())
		FETCH NEXT FROM c_cs2 INTO @gid
	END
	CLOSE c_cs2
	DEALLOCATE c_cs2
END
GO
