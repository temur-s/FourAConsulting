USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LibraryDb')
BEGIN
    CREATE DATABASE LibraryDb;
END
GO

USE LibraryDb;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Books]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Books (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Title NVARCHAR(250) NOT NULL,
        Author NVARCHAR(150) NOT NULL,
        PublishYear INT NOT NULL,
        Description NVARCHAR(MAX) NULL,
        TableOfContents XML NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Books_CreatedAt DEFAULT (GETDATE())
    );
END
GO
