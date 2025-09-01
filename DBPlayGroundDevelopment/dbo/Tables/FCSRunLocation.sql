CREATE TABLE [dbo].[FCSRunLocation] (
    [FCSRunLocationId] INT            IDENTITY (1, 1) NOT NULL,
    [Path]             VARCHAR (255)  NOT NULL,
    [ComputerName]     VARCHAR (150)  NULL,
    [FileID]           NVARCHAR (150) NULL,
    [Local]            BIT            NULL,
    [Checksum]         CHAR (32)      NOT NULL,
    CONSTRAINT [PK__FCSRunLocation] PRIMARY KEY NONCLUSTERED ([FCSRunLocationId] ASC)
);

