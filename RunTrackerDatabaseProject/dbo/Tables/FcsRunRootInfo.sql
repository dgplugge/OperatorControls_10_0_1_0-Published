CREATE TABLE [dbo].[FcsRunRootInfo] (
    [FcsRunRootInfoId] INT           IDENTITY (1, 1) NOT NULL,
    [FcsRunRootPath]   VARCHAR (200) NOT NULL,
    [SearchFlag]       BIT           NOT NULL,
    [UploadFlag]       BIT           NOT NULL,
    [FormatString]     VARCHAR (50)  NOT NULL,
    [ReserveFlag]      VARCHAR (20)  NULL,
    CONSTRAINT [PK__FcsRunRootInfo] PRIMARY KEY NONCLUSTERED ([FcsRunRootInfoId] ASC)
);

