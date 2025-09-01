CREATE TABLE [dbo].[FcsWatcherLog] (
    [FcsWatcherLogId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsFullPath]     VARCHAR (250) NOT NULL,
    [CreationTime]    DATETIME      NOT NULL,
    [FcsOldPath]      VARCHAR (250) NULL,
    CONSTRAINT [PK__FcsWatcherLog] PRIMARY KEY NONCLUSTERED ([FcsWatcherLogId] ASC)
);

