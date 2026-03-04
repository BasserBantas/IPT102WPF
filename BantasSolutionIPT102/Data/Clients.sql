CREATE TABLE [dbo].[Clients]
(
    ClientId INT IDENTITY(1,1) PRIMARY KEY,
    ClientName NVARCHAR(200) NOT NULL,
    ContactNumber NVARCHAR(50) NULL,
    Date DATETIME2 NOT NULL,
    Time NVARCHAR(20) NULL
);
