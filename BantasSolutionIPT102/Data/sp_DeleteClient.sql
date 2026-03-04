CREATE PROCEDURE dbo.sp_DeleteClient
    @ClientId INT
AS
BEGIN
    DELETE FROM dbo.Clients
    WHERE ClientId = @ClientId;
END;
GO