CREATE PROCEDURE dbo.sp_SearchClients
    @Keyword NVARCHAR(200)
AS
BEGIN
    SELECT ClientId, ClientName, ContactNumber, Date, Time
    FROM dbo.Clients
    WHERE ClientName LIKE '%' + @Keyword + '%'
       OR ContactNumber LIKE '%' + @Keyword + '%'
    ORDER BY ClientId;
END;
GO