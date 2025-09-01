CREATE TABLE [dbo].[CytometerInfo] (
    [CytometerId]          INT           IDENTITY (1, 1) NOT NULL,
    [CytometerName]        VARCHAR (50)  NOT NULL,
    [CytometerSerial]      VARCHAR (50)  NULL,
    [CytometerDescription] VARCHAR (200) NULL,
    [CytometerLocation]    VARCHAR (50)  NULL,
    CONSTRAINT [PK__CytometerInfo] PRIMARY KEY NONCLUSTERED ([CytometerId] ASC)
);

