CREATE TABLE [dbo].[FullDivaTable] (
    [FullDivaTableId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsUser]         VARCHAR (50)  NULL,
    [Rxxxxx]          VARCHAR (15)  NULL,
    [Cytometer]       VARCHAR (50)  NULL,
    [DivaYear]        VARCHAR (4)   NULL,
    [RunNumber]       INT           NULL,
    [DivaYYYYMMDD]    VARCHAR (8)   NULL,
    [RunDate]         DATETIME      NOT NULL,
    [DivaPath]        VARCHAR (250) NOT NULL,
    CONSTRAINT [PK__FullDivaTable] PRIMARY KEY NONCLUSTERED ([FullDivaTableId] ASC)
);

