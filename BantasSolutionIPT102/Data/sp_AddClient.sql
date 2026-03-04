CREATE PROCEDURE dbo.sp_AddClient
    @ClientName NVARCHAR(200),
    @ContactNumber NVARCHAR(50),
    @Date DATETIME2,
    @Time NVARCHAR(20)
AS
BEGIN
    INSERT INTO dbo.Clients (ClientName, ContactNumber, Date, Time)
    VALUES (@ClientName, @ContactNumber, @Date, @Time);
END;
GO