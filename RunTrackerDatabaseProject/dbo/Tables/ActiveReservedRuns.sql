CREATE TABLE [dbo].[ActiveReservedRuns] (
    [ReservedRunName]    NCHAR (6)   NOT NULL,
    [ReservedUser]       NCHAR (50)  NOT NULL,
    [ReservedPath]       NCHAR (250) NULL,
    [ReservedDate]       DATETIME    NOT NULL,
    [ReservedCytoSerial] INT         NOT NULL,
    [ReservedPC]         NCHAR (25)  NOT NULL,
    CONSTRAINT [PK_ActiveReservedRuns] PRIMARY KEY CLUSTERED ([ReservedRunName] ASC, [ReservedUser] ASC),
    CONSTRAINT [fk_cytometer] FOREIGN KEY ([ReservedCytoSerial]) REFERENCES [dbo].[CytometerInfo] ([CytometerId])
);

