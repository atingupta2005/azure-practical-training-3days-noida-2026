IF OBJECT_ID('dbo.Orders','U') IS NULL
BEGIN
 CREATE TABLE dbo.Orders (Id int NOT NULL PRIMARY KEY, Status nvarchar(30) NOT NULL);
END;
