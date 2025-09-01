CREATE TABLE [dbo].[DivaWatcherTable] (
    [DivaWatcherTableId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsUser]            VARCHAR (50)  NULL,
    [Rxxxxx]             VARCHAR (15)  NULL,
    [Cytometer]          VARCHAR (50)  NULL,
    [DivaYear]           VARCHAR (4)   NULL,
    [RunNumber]          INT           NULL,
    [DivaYYYYMMDD]       VARCHAR (8)   NULL,
    [RunDate]            DATETIME      NOT NULL,
    [DivaPath]           VARCHAR (250) NOT NULL,
    CONSTRAINT [PK__DivaWatcherTable] PRIMARY KEY NONCLUSTERED ([DivaWatcherTableId] ASC)
);

