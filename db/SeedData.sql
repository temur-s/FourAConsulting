USE LibraryDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books (Title, Author, PublishYear, Description, TableOfContents)
    VALUES 
    (
        N'Clean Code',
        N'Robert C. Martin',
        2008,
        N'A Handbook of Agile Software Craftsmanship',
        N'<toc><chapter number="1"><title>Clean Code</title><page>1</page></chapter><chapter number="2"><title>Meaningful Names</title><page>17</page></chapter><chapter number="3"><title>Functions</title><page>29</page></chapter></toc>'
    ),
    (
        N'CLR via C#',
        N'Jeffrey Richter',
        2012,
        N'Deep dive into the CLR and .NET runtime internals',
        N'<toc><chapter number="1"><title>The CLR Execution Model</title><page>1</page></chapter><chapter number="2"><title>Building, Packaging, and Deploying</title><page>31</page></chapter></toc>'
    ),
    (
        N'Design Patterns',
        N'Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides',
        1994,
        N'Elements of Reusable Object-Oriented Software',
        N'<toc><chapter number="1"><title>Introduction</title><page>1</page></chapter><chapter number="2"><title>Creational Patterns</title><page>81</page></chapter><chapter number="3"><title>Structural Patterns</title><page>137</page></chapter></toc>'
    );
END;
GO