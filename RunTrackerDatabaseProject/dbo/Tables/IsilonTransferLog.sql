CREATE TABLE [dbo].[IsilonTransferLog] (
    [IsilonPath]       NCHAR (250) NOT NULL,
    [TransferStart]    DATETIME    NULL,
    [TransferStop]     DATETIME    NULL,
    [TransferDuration] INT         NULL,
    [TransferSize]     INT         NULL,
    [TransferChecksum] NCHAR (32)  NULL,
    [Machine]          NCHAR (50)  NULL,
    [NciUser]          NCHAR (50)  NULL,
    [Rxxxxx]           NCHAR (6)   NULL,
    [ExperDate]        DATETIME    NULL,
    CONSTRAINT [PK_IsilonTransferLog] PRIMARY KEY CLUSTERED ([IsilonPath] ASC)
);

