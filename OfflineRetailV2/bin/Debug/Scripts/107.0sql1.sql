IF NOT EXISTS (
	SELECT * 
	FROM syscolumns 
	WHERE ID = OBJECT_ID('[dbo].[StoreInfo]') 
	  AND NAME = 'isPost'
)
BEGIN
	ALTER TABLE StoreInfo ADD isPost bit NOT NULL CONSTRAINT DF_StoreInfo_isPost DEFAULT 0;
END

IF NOT EXISTS (
	SELECT * 
	FROM syscolumns 
	WHERE ID = OBJECT_ID('[dbo].[StoreInfo]') 
	  AND NAME = 'PostDate'
)
BEGIN
	ALTER TABLE StoreInfo ADD PostDate datetime NULL;
END

IF NOT EXISTS (
	SELECT * 
	FROM syscolumns 
	WHERE ID = OBJECT_ID('[dbo].[StoreInfo]') 
	  AND NAME = 'isUpdated'
)
BEGIN
	ALTER TABLE StoreInfo ADD isUpdated bit NOT NULL CONSTRAINT DF_StoreInfo_isUpdated DEFAULT 0;
END

IF NOT EXISTS (
	SELECT * 
	FROM syscolumns 
	WHERE ID = OBJECT_ID('[dbo].[StoreInfo]') 
	  AND NAME = 'UpdatedDate'
)
BEGIN
	ALTER TABLE StoreInfo ADD UpdatedDate datetime NULL;
END

IF NOT EXISTS (
	SELECT * 
	FROM syscolumns 
	WHERE ID = OBJECT_ID('[dbo].[StoreInfo]') 
	  AND NAME = 'LastSyncDate'
)
BEGIN
	ALTER TABLE StoreInfo ADD LastSyncDate datetime NULL;
END
