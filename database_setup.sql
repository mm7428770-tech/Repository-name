-- ==============================================================================
-- Taibah University - College of Computer Science and Engineering
-- Department of Information Systems
-- Web Application Development 2 - Complete Lab & Slide Database Setup Script
-- Compatible with SQL Server (LocalDB / Express / Azure SQL / MyWindowsHosting)
-- NOTE for Lab 11 Part 3 (Azure SQL / MyWindowsHosting):
-- When running on cloud hosting where the database is already created from the portal,
-- select your database in SSMS and run starting from Section 1 (skipping USE [master] / CREATE DATABASE).
-- ==============================================================================

USE [master];
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'newdb')
BEGIN
    CREATE DATABASE [newdb];
END
GO

USE [newdb];
GO

-- ------------------------------------------------------------------------------
-- 1. Phones Table (Lab 3 & ADO.NET Slides)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.phones', N'U') IS NOT NULL DROP TABLE dbo.phones;
CREATE TABLE [dbo].[phones] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [username] VARCHAR (50) NULL,
    [usernumber] VARCHAR (20) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[phones] ([username], [usernumber]) VALUES 
('aiman', '6666'),
('ali', '2222'),
('omar', '3333'),
('zeayd', '1111');
GO

-- ------------------------------------------------------------------------------
-- 2. Client Table (Breaking Large Entity Slide: client & accounts)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.client', N'U') IS NOT NULL DROP TABLE dbo.client;
CREATE TABLE [dbo].[client] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [age] INT NULL,
    [email] VARCHAR (50) NULL,
    [job] VARCHAR (50) NULL,
    [married] BIT NULL,
    [gender] VARCHAR (50) NULL,
    [location] VARCHAR (MAX) NULL DEFAULT (' '),
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[client] ([name], [age], [email], [job], [married], [gender], [location]) VALUES 
('aiman', 33, 'aiman@edu.com', 'teacher', 1, 'male', 'Madinah'),
('ali', 32, 'ali@edu.com', 'doctor', 0, 'male', 'Yanbu'),
('samer', 28, 'er@hotmail.com', 'teacher', 1, 'male', 'Riyadh');
GO

-- ------------------------------------------------------------------------------
-- 3. Accounts Table (Slide: accounts)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.accounts', N'U') IS NOT NULL DROP TABLE dbo.accounts;
CREATE TABLE [dbo].[accounts] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [pass] VARCHAR (50) NULL,
    [role] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[accounts] ([name], [pass], [role]) VALUES 
('aiman', '1234', 'customer'),
('ali', '1234', 'customer'),
('admin', 'admin', 'admin');
GO

-- ------------------------------------------------------------------------------
-- 4. Categories Table (mycata)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.categories', N'U') IS NOT NULL DROP TABLE dbo.categories;
CREATE TABLE [dbo].[categories] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [category] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[categories] ([category]) VALUES 
('IS'),
('CS'),
('CE'),
('MS'),
('IT');
GO

-- ------------------------------------------------------------------------------
-- 5. Book Table (Book Store & Shopping Cart)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.book', N'U') IS NOT NULL DROP TABLE dbo.book;
CREATE TABLE [dbo].[book] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [title] VARCHAR (50) NULL,
    [info] VARCHAR (50) NULL,
    [price] DECIMAL (5, 1) NULL,
    [discount] VARCHAR (50) NULL,
    [pubdate] DATE NULL,
    [category] INT NULL,
    [bookquantity] INT NULL,
    [imgfile] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[book] ([title], [info], [price], [discount], [pubdate], [category], [bookquantity], [imgfile]) VALUES 
('book1', 'do info', 110.0, 'no', '2025-09-30', 1, 30, 'book2.jpg'),
('book2', 'info2', 33.0, 'no', '2025-09-11', 2, 40, 'book1.jpg'),
('book3', 'info3', 21.0, 'no', '2022-10-13', 2, 50, 'book3.jpg'),
('boo8', 'advanced algorithms', 23.0, 'no', '2025-11-01', 2, 15, 'book2.jpg');
GO

-- ------------------------------------------------------------------------------
-- 6. Book1 Table (Slide: File Upload & Download)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.book1', N'U') IS NOT NULL DROP TABLE dbo.book1;
CREATE TABLE [dbo].[book1] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [bookname] VARCHAR (50) NULL,
    [action] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[book1] ([bookname], [action]) VALUES 
('Math basic', 'sample.docx'),
('ASP.Net', 'aspnet.pdf'),
('C# intro', 'intro.docx');
GO

-- ------------------------------------------------------------------------------
-- 7. Items Table (Slide & Lab 7: Web API & Scaffolding)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL DROP TABLE dbo.items;
CREATE TABLE [dbo].[items] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [description] VARCHAR (MAX) NULL,
    [price] INT NULL,
    [quantity] INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[items] ([description], [price], [quantity]) VALUES 
('pepsi', 2, 1000),
('rice', 35, 150),
('tea', 10, 500);
GO

-- ------------------------------------------------------------------------------
-- 8. UsersAccounts Table (Lab 6 Authentication)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.usersaccounts', N'U') IS NOT NULL DROP TABLE dbo.usersaccounts;
CREATE TABLE [dbo].[usersaccounts] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [pass] VARCHAR (50) NULL,
    [role] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[usersaccounts] ([name], [pass], [role]) VALUES 
('aiman', '1111', 'customer'),
('ali', '2222', 'customer'),
('emad', '3333', 'admin');
GO

-- ------------------------------------------------------------------------------
-- 9. MyOrders Table (Complex Report & Joins)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.myorders', N'U') IS NOT NULL DROP TABLE dbo.myorders;
CREATE TABLE [dbo].[myorders] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [custid] INT NULL,
    [bookid] INT NULL,
    [buydate] DATE DEFAULT (GETDATE()) NULL,
    [quantity] INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[myorders] ([custid], [bookid], [buydate], [quantity]) VALUES 
(1, 1, '2025-08-22', 3),
(1, 2, '2025-10-06', 2),
(2, 3, '2025-10-06', 4);
GO

-- ------------------------------------------------------------------------------
-- 10. BookOrder Table (Shopping Cart Orders)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.bookorder', N'U') IS NOT NULL DROP TABLE dbo.bookorder;
CREATE TABLE [dbo].[bookorder] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [custname] VARCHAR (50) NOT NULL,
    [orderdate] DATE DEFAULT (GETDATE()) NOT NULL,
    [total] INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- ------------------------------------------------------------------------------
-- 11. OrderLine Table (Shopping Cart Items)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.orderline', N'U') IS NOT NULL DROP TABLE dbo.orderline;
CREATE TABLE [dbo].[orderline] (
    [id] INT IDENTITY (1, 1) NOT NULL,
    [itemname] VARCHAR (50) NOT NULL,
    [itemquant] INT NOT NULL,
    [itemprice] DECIMAL (5, 1) NULL,
    [orderid] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

-- ------------------------------------------------------------------------------
-- 12. POrder Table (MAUI Pizza Shop)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.porder', N'U') IS NOT NULL DROP TABLE dbo.porder;
CREATE TABLE [dbo].[porder] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [custname] VARCHAR (50) NOT NULL,
    [orderdate] DATE DEFAULT (GETDATE()) NOT NULL,
    [total] INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- ------------------------------------------------------------------------------
-- 13. UserTable (MAUI Remote Login)
-- ------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.usertable', N'U') IS NOT NULL DROP TABLE dbo.usertable;
CREATE TABLE [dbo].[usertable] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [username] VARCHAR (50) NULL,
    [userpass] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

INSERT INTO [dbo].[usertable] ([username], [userpass]) VALUES 
('aiman', '1234'),
('ali', '5678'),
('admin', 'admin');
GO
