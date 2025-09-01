CREATE PROCEDURE [dbo].[FcsRunInfo_Insert]
	@UniqueName nvarchar(150),
	@MachineName nvarchar(255),
	@FcsUser nvarchar(255),
	@FcsRun nvarchar(255),
	@FCSRunDateTime datetime,
	@FCSRunInfoId int OUTPUT
AS
INSERT INTO FCSRunInfo(UniqueName, MachineName, FcsUser, FcsRun, FCSRunDateTime)
VALUES(@UniqueName, @MachineName, @FcsUser, @FcsRun, @FCSRunDateTime);

SELECT @FCSRunInfoId = SCOPE_IDENTITY();
