USE Retail2020DB
GO

--========================== Consignor report security ========================
DECLARE @slcount INT
DECLARE @gid INT

SELECT @slcount = COUNT(*) FROM securitypermission WHERE SecurityCode = '14cs1'
IF @slcount = 0
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (560, 14, 'Reports', '14cs1', 'Consignor - Commission / Payout Report', GETDATE())

	DECLARE c_csrep1 CURSOR FOR SELECT ID FROM SecurityGroup
	OPEN c_csrep1
	FETCH NEXT FROM c_csrep1 INTO @gid
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '14cs1', 'Y', 0, GETDATE(), 0, GETDATE())
		FETCH NEXT FROM c_csrep1 INTO @gid
	END
	CLOSE c_csrep1
	DEALLOCATE c_csrep1
END
GO

DECLARE @slcount INT
DECLARE @gid INT

SELECT @slcount = COUNT(*) FROM securitypermission WHERE SecurityCode = '14cs2'
IF @slcount = 0
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (561, 14, 'Reports', '14cs2', 'Consignor - Sales Summary Report', GETDATE())

	DECLARE c_csrep2 CURSOR FOR SELECT ID FROM SecurityGroup
	OPEN c_csrep2
	FETCH NEXT FROM c_csrep2 INTO @gid
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
		VALUES (@gid, '14cs2', 'Y', 0, GETDATE(), 0, GETDATE())
		FETCH NEXT FROM c_csrep2 INTO @gid
	END
	CLOSE c_csrep2
	DEALLOCATE c_csrep2
END
GO
