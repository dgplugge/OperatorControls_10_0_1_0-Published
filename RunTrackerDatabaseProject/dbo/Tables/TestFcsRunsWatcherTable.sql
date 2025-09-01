CREATE TABLE [dbo].[TestFcsRunsWatcherTable] (
    [FcsRunsWatcherTableId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsUser]               VARCHAR (50)  NULL,
    [RunName]               VARCHAR (50)  NULL,
    [CreationDate]          DATETIME      NOT NULL,
    [FcsRunPath]            VARCHAR (250) NOT NULL,
    CONSTRAINT [PK__TestFcsRunsWatcherTable] PRIMARY KEY NONCLUSTERED ([FcsRunsWatcherTableId] ASC)
);

