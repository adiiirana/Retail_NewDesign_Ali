-- SumUpInfo.HostName: SumUp settings per till (computer) instead of per user.
-- Rows saved before this script keep an empty HostName; a till uses their keys until its own settings are saved.
IF COL_LENGTH('dbo.SumUpInfo', 'HostName') IS NULL
BEGIN
    ALTER TABLE [dbo].[SumUpInfo]
    ADD [HostName] [nvarchar](64) NOT NULL
        CONSTRAINT [DF_SumUpInfo_HostName] DEFAULT ('');
END
GO
