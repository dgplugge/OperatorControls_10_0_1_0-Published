CREATE TABLE [dbo].[ExperRootPaths] (
    [ExperRootPathsId] INT           IDENTITY (1, 1) NOT NULL,
    [ExperRootPath]    VARCHAR (250) NULL,
    CONSTRAINT [PK__ExperRootPaths] PRIMARY KEY NONCLUSTERED ([ExperRootPathsId] ASC)
);

