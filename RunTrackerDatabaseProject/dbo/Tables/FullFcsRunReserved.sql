CREATE TABLE [dbo].[FullFcsRunReserved] (
    [FullFcsRunReservedId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsUser]              VARCHAR (50)  NOT NULL,
    [ReserveCytometer]     VARCHAR (50)  NULL,
    [ReservePC]            VARCHAR (50)  NULL,
    [ReserveDate]          DATETIME      NOT NULL,
    [ReserveRun]           VARCHAR (6)   NOT NULL,
    [FullReservePath]      VARCHAR (250) NOT NULL,
    CONSTRAINT [PK__FullFcsRunReserved] PRIMARY KEY NONCLUSTERED ([FullFcsRunReservedId] ASC)
);

