USE LibraryDb;
GO

-- Select All Books
CREATE OR ALTER PROCEDURE dbo.sp_GetAllBooks
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Title, Author, PublishYear, Description, TableOfContents, CreatedAt
    FROM dbo.Books
    ORDER BY Id DESC;
END;
GO

-- Select Book By ID
CREATE OR ALTER PROCEDURE dbo.sp_GetBookById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Title, Author, PublishYear, Description, TableOfContents, CreatedAt
    FROM dbo.Books
    WHERE Id = @Id;
END;
GO

-- Insert Book
CREATE OR ALTER PROCEDURE dbo.sp_InsertBook
    @Title NVARCHAR(250),
    @Author NVARCHAR(150),
    @PublishYear INT,
    @Description NVARCHAR(MAX),
    @TableOfContents XML,
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Books (Title, Author, PublishYear, Description, TableOfContents)
    VALUES (@Title, @Author, @PublishYear, @Description, @TableOfContents);

    SET @NewId = SCOPE_IDENTITY();
END;
GO

-- Update Book
CREATE OR ALTER PROCEDURE dbo.sp_UpdateBook
    @Id INT,
    @Title NVARCHAR(250),
    @Author NVARCHAR(150),
    @PublishYear INT,
    @Description NVARCHAR(MAX),
    @TableOfContents XML
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Books
    SET Title = @Title,
        Author = @Author,
        PublishYear = @PublishYear,
        Description = @Description,
        TableOfContents = @TableOfContents
    WHERE Id = @Id;
END;
GO

-- Delete Book
CREATE OR ALTER PROCEDURE dbo.sp_DeleteBook
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Books WHERE Id = @Id;
END;
GO

-- Query Specific Nodes from XML Column
CREATE OR ALTER PROCEDURE dbo.sp_GetChaptersByBookId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        b.Id AS BookId,
        b.Title AS BookTitle,
        T.c.value('@number', 'INT') AS ChapterNumber,
        T.c.value('title[1]', 'NVARCHAR(200)') AS ChapterTitle,
        T.c.value('page[1]', 'INT') AS PageNumber
    FROM dbo.Books b
    CROSS APPLY b.TableOfContents.nodes('/toc/chapter') AS T(c)
    WHERE b.Id = @Id;
END;
GO
