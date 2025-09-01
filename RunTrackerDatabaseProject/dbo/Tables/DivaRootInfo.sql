CREATE TABLE [dbo].[DivaRootInfo] (
    [DivaRootPath] NCHAR (250) NOT NULL,
    [SearchFlag]   BIT         NULL,
    [UploadFlag]   BIT         NULL,
    [FormatString] NCHAR (10)  NULL,
    CONSTRAINT [PK_DivaRootInfo] PRIMARY KEY CLUSTERED ([DivaRootPath] ASC)
);

