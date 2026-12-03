IF DB_ID(N'SMTLab10') IS NULL
    CREATE DATABASE [SMTLab10];
GO
USE [SMTLab10];
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL CHECK (Price > 0),
        Description NVARCHAR(300) NULL
    );
END;
GO
