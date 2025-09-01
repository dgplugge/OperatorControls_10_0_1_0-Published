CREATE TABLE [dbo].[FcsRunsRecentByUser]
(
	[FcsRunsRecentByUserId] INT NOT NULL PRIMARY KEY IDENTITY, 
    [FcsUser] VARCHAR(30) NULL, 
    [Rxxxxx] CHAR(8) NULL, 
    [RunNum] INT NULL, 
    [RunDate] DATETIME NULL, 
    [Cytometer] VARCHAR(50) NULL, 
    [FcsRunPath] VARCHAR(250) NULL
)
