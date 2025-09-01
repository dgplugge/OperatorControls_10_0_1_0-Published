CREATE TABLE [dbo].[FCSRunInfo] (
    [FCSRunInfoId]   INT            IDENTITY (1, 1) NOT NULL,
    [UniqueName]     VARCHAR (150)  NOT NULL,
    [MachineName]    NVARCHAR (50)  NOT NULL,
    [FcsUser]        NVARCHAR (50)  NOT NULL,
    [FcsRun]         NVARCHAR (50)  NOT NULL,
    [FCSRunDateTime] DATETIME       NOT NULL,
    [Checksum]       CHAR (32)      NOT NULL,
    [Diskspace]      FLOAT (53)     NOT NULL,
    [FileID]         NVARCHAR (150) NULL,
    CONSTRAINT [PK_FCSRunInfo] PRIMARY KEY CLUSTERED ([FCSRunInfoId] ASC)
);

