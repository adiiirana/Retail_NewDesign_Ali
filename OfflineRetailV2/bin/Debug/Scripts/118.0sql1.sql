USE Retail2020DB
GO

--========================== Ensure Consignor report security (14cs1 / 14cs2) ========================
-- Idempotent: safe if 117 already ran correctly; repairs DBs that upgraded without these codes.

IF NOT EXISTS (SELECT 1 FROM securitypermission WHERE SecurityCode = '14cs1')
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (560, 14, 'Reports', '14cs1', 'Consignor - Commission / Payout Report', GETDATE())
END
GO

IF NOT EXISTS (SELECT 1 FROM securitypermission WHERE SecurityCode = '14cs2')
BEGIN
	INSERT INTO securitypermission(SlNo, GroupSlNo, SecurityGroup, SecurityCode, SecurityDesc, CreatedOn)
	VALUES (561, 14, 'Reports', '14cs2', 'Consignor - Sales Summary Report', GETDATE())
END
GO

INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
SELECT sg.ID, '14cs1', 'Y', 0, GETDATE(), 0, GETDATE()
FROM SecurityGroup sg
WHERE NOT EXISTS (
	SELECT 1 FROM GroupPermission gp
	WHERE gp.GroupID = sg.ID AND gp.SecurityCode = '14cs1'
)
GO

INSERT INTO GroupPermission(GroupID, SecurityCode, PermissionFlag, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn)
SELECT sg.ID, '14cs2', 'Y', 0, GETDATE(), 0, GETDATE()
FROM SecurityGroup sg
WHERE NOT EXISTS (
	SELECT 1 FROM GroupPermission gp
	WHERE gp.GroupID = sg.ID AND gp.SecurityCode = '14cs2'
)
GO
