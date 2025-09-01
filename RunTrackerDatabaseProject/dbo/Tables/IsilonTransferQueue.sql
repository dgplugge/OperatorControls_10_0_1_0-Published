CREATE TABLE [dbo].[IsilonTransferQueue] (
    [Checksum]   NCHAR (32)  NOT NULL,
    [NihUser]    NCHAR (50)  NULL,
    [Rxxxxx]     NCHAR (6)   NULL,
    [Machine]    NCHAR (50)  NULL,
    [ExperDate]  DATETIME    NULL,
    [YYYYMMDD]   NCHAR (8)   NULL,
    [ExperSize]  FLOAT (53)  NULL,
    [SourcePath] NCHAR (250) NULL,
    [TargetPath] NCHAR (250) NULL,
    CONSTRAINT [PK_IsilonTransferQueue] PRIMARY KEY CLUSTERED ([Checksum] ASC)
);

