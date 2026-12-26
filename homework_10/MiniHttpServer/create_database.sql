IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(255) NOT NULL,
        Age INT NOT NULL
    );

    INSERT INTO Users (Name, Email, Age)
    VALUES
        (N'Alex', N'alex@example.com', 20),
        (N'Maria', N'maria@example.com', 21),
        (N'Ivan', N'ivan@example.com', 19);
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE Products
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL
    );

    INSERT INTO Products (Name, Price)
    VALUES
        (N'Screwdriver', 199.99),
        (N'Wrench', 49.50),
        (N'Hammer', 149.00);
END
GO