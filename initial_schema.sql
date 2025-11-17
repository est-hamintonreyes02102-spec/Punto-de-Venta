-- Create Roles Table
CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL
);

-- Create Users Table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);

-- Create Categories Table
CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX)
);

-- Create Suppliers Table
CREATE TABLE Suppliers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    ContactName NVARCHAR(200),
    Phone NVARCHAR(50),
    Email NVARCHAR(100),
    Address NVARCHAR(MAX)
);

-- Create Products Table
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Brand NVARCHAR(100),
    PurchasePrice DECIMAL(18, 2) NOT NULL,
    SalePrice DECIMAL(18, 2) NOT NULL,
    Stock INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CategoryId INT NOT NULL,
    SupplierId INT,
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);

-- Create Customers Table
CREATE TABLE Customers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(50),
    Email NVARCHAR(100),
    Address NVARCHAR(MAX)
);

-- Create Sales Table
CREATE TABLE Sales (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    InvoiceNumber NVARCHAR(50) NOT NULL,
    Total DECIMAL(18, 2) NOT NULL,
    Discount DECIMAL(18, 2) NOT NULL DEFAULT 0,
    Tax DECIMAL(18, 2) NOT NULL DEFAULT 0,
    UserId INT NOT NULL,
    CustomerId INT,
    CONSTRAINT FK_Sales_Users FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

-- Create SaleDetails Table
CREATE TABLE SaleDetails (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SaleId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    Discount DECIMAL(18, 2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_SaleDetails_Sales FOREIGN KEY (SaleId) REFERENCES Sales(Id),
    CONSTRAINT FK_SaleDetails_Products FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- Seed Data
INSERT INTO Roles (Name) VALUES ('Administrator'), ('Vendedor');
GO

INSERT INTO Users (Username, PasswordHash, RoleId) VALUES ('admin', '$2a$11$Zl.aJ.8.p.0/aJ8iHc.94u0iH/.4q0H5q/gC8E9.2.Ua.0P9q3yC.', 1);
GO
