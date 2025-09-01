CREATE TABLE [dbo].[FcsRunRootPaths] (
    [FcsRunRootPathsId] INT          IDENTITY (1, 1) NOT NULL,
    [FcsRunRootPath]    VARCHAR (50) NOT NULL,
    CONSTRAINT [PK__FcsRunRootPaths] PRIMARY KEY NONCLUSTERED ([FcsRunRootPathsId] ASC)
);

