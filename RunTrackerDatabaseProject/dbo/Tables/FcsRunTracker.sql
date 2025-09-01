CREATE TABLE [dbo].[FcsRunTracker] (
    [FcsRunTrackerId] INT          IDENTITY (1, 1) NOT NULL,
    [FcsUser]         VARCHAR (50) NOT NULL,
    [LastRun]         VARCHAR (6)  NOT NULL,
    CONSTRAINT [PK__FcsRunTracker] PRIMARY KEY NONCLUSTERED ([FcsRunTrackerId] ASC)
);

