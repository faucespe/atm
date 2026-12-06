-- Create Data Base
IF NOT EXISTS (SELECT * FROM sys.databases where name = 'AtmDb')
BEGIN
	CREATE DATABASE AtmDb
END
GO

USE AtmDb
go

-- Create table Account
IF NOT EXISTS (SELECT * FROM sys.sysobjects where name = 'Account' AND xtype = 'U')
BEGIN
	CREATE TABLE Account (
		Id INT IDENTITY(1,1) NOT NULL,
		[Name] VARCHAR(15) NOT NULL,
		Balance DECIMAL(10,2) NOT NULL,
		CONSTRAINT PK_AccountId PRIMARY KEY (Id),
	)
END
GO

-- Create table TransactionType
IF NOT EXISTS (SELECT * FROM sys.sysobjects where name = 'TransactionType' AND xtype = 'U')
BEGIN
	CREATE TABLE TransactionType (
		Id INT NOT NULL,
		[Type] VARCHAR(50) NOT NULL,
		CONSTRAINT PK_TransactionTypeId PRIMARY KEY (Id),
	)
END
GO

-- Create table Transaction
IF NOT EXISTS (SELECT * FROM sys.sysobjects where name = 'Transaction' AND xtype = 'U')
BEGIN
	CREATE TABLE [Transaction] (
		Id INT IDENTITY(1,1) NOT NULL,
		[Description] VARCHAR(50) NOT NULL,
		Amount DECIMAL(10,2) NOT NULL,
		AccountId INT NOT NULL,
		TransactionTypeId INT NOT NULL,
		CreatedAt DATETIME2 (7),
		CONSTRAINT PK_TransactionId PRIMARY KEY (Id),
		CONSTRAINT FK_Account_Transaction FOREIGN KEY (AccountId) REFERENCES Account (Id),
		CONSTRAINT FK_TransactionType_Transaction FOREIGN KEY (TransactionTypeId) REFERENCES TransactionType (Id),
	)
END
GO
