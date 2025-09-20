-- Stored Procedure: Get All Books with Their Categories

CREATE PROCEDURE [dbo].[GetAllBooksWithCategories]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        b.Id AS BookId,
        b.Title,
        b.Author,
        b.Year,
        c.Id AS CategoryId,
        c.Name AS CategoryName
    FROM Books b
    LEFT JOIN BookCategories bc ON b.Id = bc.BookId
    LEFT JOIN Categories c ON bc.CategoryId = c.Id
    ORDER BY b.Id, c.Id;
END