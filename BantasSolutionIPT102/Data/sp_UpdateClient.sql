CREATE PROCEDURE dbo.sp_UpdateClient
    @ClientId INT,
    @ClientName NVARCHAR(200),
    @ContactNumber NVARCHAR(50),
    @Date DATETIME2,
    @Time NVARCHAR(20)
AS
BEGIN
    UPDATE dbo.Clients
    SET ClientName = @ClientName,
        ContactNumber = @ContactNumber,
        Date = @Date,
        Time = @Time
    WHERE ClientId = @ClientId;
END;
GO