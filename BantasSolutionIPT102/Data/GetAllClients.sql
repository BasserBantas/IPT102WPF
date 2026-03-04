CREATE PROCEDURE dbo.sp_GetAllClients
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ClientId, ClientName, ContactNumber, Date, Time
    FROM dbo.Clients
    ORDER BY ClientId;
END;
GO