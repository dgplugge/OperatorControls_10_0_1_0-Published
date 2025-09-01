CREATE TABLE [dbo].[DivaUserPaths] (
    [DivaUserPathsId]  INT           IDENTITY (1, 1) NOT NULL,
    [FcsUser]          VARCHAR (50)  NOT NULL,
    [ExperPath]        VARCHAR (250) NOT NULL,
    [UserAssignedFlag] BIT           NULL,
    [ValidDivaFlag]    BIT           NULL,
    CONSTRAINT [PK__DivaUserPaths] PRIMARY KEY NONCLUSTERED ([DivaUserPathsId] ASC)
);

