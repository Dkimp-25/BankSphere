-- =========================================================
-- PART 1: CREATE DATABASE
-- =========================================================
CREATE DATABASE BankSphereDB;
GO

USE BankSphereDB;
GO

-- =========================================================
-- PART 2: CREATE TABLES WITH CONSTRAINTS (DDL)
-- =========================================================

-- 1. Customer Table
CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    NationalID NVARCHAR(30) NOT NULL UNIQUE
);

-- 2. Account Table
CREATE TABLE Account (
    AccountID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    AccountType NVARCHAR(20) NOT NULL,
    Balance DECIMAL(15,2) NOT NULL CHECK (Balance >= 0),
    OpenedDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CONSTRAINT FK_Account_Customer FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
);

-- 3. Transaction Table (Square brackets used because Transaction is a SQL keyword)
CREATE TABLE [Transaction] (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    AccountID INT NOT NULL,
    TransactionType NVARCHAR(20) NOT NULL,
    Amount DECIMAL(15,2) NOT NULL CHECK (Amount > 0),
    TransactionDate DATETIME2 NOT NULL,
    RelatedAccountID INT NULL,
    CONSTRAINT FK_Transaction_Account FOREIGN KEY (AccountID) REFERENCES Account(AccountID)
);

-- 4. Branch Table
CREATE TABLE Branch (
    BranchID INT IDENTITY(1,1) PRIMARY KEY,
    BranchName NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL
);

-- 5. Card Table
CREATE TABLE Card (
    CardID INT IDENTITY(1,1) PRIMARY KEY,
    AccountID INT NOT NULL,
    CardNumberMasked NVARCHAR(20) NOT NULL,
    ExpiryDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Card_Account FOREIGN KEY (AccountID) REFERENCES Account(AccountID)
);

-- 6. FraudFlag Table
CREATE TABLE FraudFlag (
    FlagID INT IDENTITY(1,1) PRIMARY KEY,
    TransactionID INT NOT NULL,
    Reason NVARCHAR(200) NOT NULL,
    FlaggedOn DATETIME2 NOT NULL,
    Reviewed BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_FraudFlag_Transaction FOREIGN KEY (TransactionID) REFERENCES [Transaction](TransactionID)
);


-- =========================================================
-- PART 3: INSERT 10 SAMPLE ROWS INTO EACH TABLE (DML)
-- =========================================================

-- 1. Customer (10 rows)
INSERT INTO Customer (FirstName, LastName, Email, NationalID) VALUES
('Arun', 'Kumar', 'arun.kumar@email.com', 'NID1001'),
('Priya', 'Sharma', 'priya.sharma@email.com', 'NID1002'),
('Karthik', 'Raja', 'karthik.raja@email.com', 'NID1003'),
('Divya', 'Nair', 'divya.nair@email.com', 'NID1004'),
('Vikram', 'Singh', 'vikram.singh@email.com', 'NID1005'),
('Meera', 'Menon', 'meera.menon@email.com', 'NID1006'),
('Suresh', 'Babu', 'suresh.babu@email.com', 'NID1007'),
('Anitha', 'Raj', 'anitha.raj@email.com', 'NID1008'),
('Rahul', 'Verma', 'rahul.verma@email.com', 'NID1009'),
('Sneha', 'Patel', 'sneha.patel@email.com', 'NID1010');

-- 2. Account (10 rows)
INSERT INTO Account (CustomerID, AccountType, Balance, OpenedDate, Status) VALUES
(1, 'Savings', 25000.00, '2024-01-15', 'Active'),
(2, 'Checking', 15500.50, '2024-02-10', 'Active'),
(3, 'Savings', 50000.00, '2024-03-05', 'Active'),
(4, 'Checking', 8200.00, '2024-04-20', 'Frozen'),
(5, 'Savings', 120000.00, '2024-05-12', 'Active'),
(6, 'Checking', 4500.75, '2024-06-18', 'Active'),
(7, 'Savings', 0.00, '2024-07-22', 'Closed'),
(8, 'Checking', 32000.00, '2024-08-30', 'Active'),
(9, 'Savings', 19500.00, '2024-09-14', 'Active'),
(10, 'Checking', 67000.25, '2024-10-01', 'Active');

-- 3. Transaction (10 rows)
INSERT INTO [Transaction] (AccountID, TransactionType, Amount, TransactionDate, RelatedAccountID) VALUES
(1, 'Deposit', 5000.00, '2026-01-10 10:15:00', NULL),
(2, 'Withdrawal', 2000.00, '2026-01-11 11:30:00', NULL),
(1, 'Transfer', 3000.00, '2026-01-12 14:20:00', 2),
(3, 'Deposit', 15000.00, '2026-01-15 09:45:00', NULL),
(5, 'Transfer', 25000.00, '2026-01-18 16:10:00', 8),
(6, 'Withdrawal', 1200.00, '2026-01-20 12:00:00', NULL),
(8, 'Deposit', 10000.00, '2026-01-22 15:30:00', NULL),
(9, 'Transfer', 4500.00, '2026-01-25 17:05:00', 1),
(10, 'Withdrawal', 8000.00, '2026-01-28 18:40:00', NULL),
(5, 'Transfer', 24000.00, '2026-01-18 16:11:00', 8);

-- 4. Branch (10 rows)
INSERT INTO Branch (BranchName, City) VALUES
('Anna Nagar Main Branch', 'Chennai'),
('T Nagar Retail Branch', 'Chennai'),
('Gandhipuram Central', 'Coimbatore'),
('RS Puram Branch', 'Coimbatore'),
('KK Nagar Branch', 'Madurai'),
('Cantonment Branch', 'Trichy'),
('Fairlands Branch', 'Salem'),
('Indiranagar Hub', 'Bengaluru'),
('Koramangala Branch', 'Bengaluru'),
('Banjara Hills Branch', 'Hyderabad');

-- 5. Card (10 rows)
INSERT INTO Card (AccountID, CardNumberMasked, ExpiryDate, Status) VALUES
(1, '**** **** **** 4821', '2028-05-31', 'Active'),
(2, '**** **** **** 1934', '2027-11-30', 'Active'),
(3, '**** **** **** 7742', '2029-01-31', 'Active'),
(4, '**** **** **** 3390', '2027-08-31', 'Blocked'),
(5, '**** **** **** 9012', '2028-12-31', 'Active'),
(6, '**** **** **** 5561', '2025-10-31', 'Expired'),
(7, '**** **** **** 8823', '2027-04-30', 'Blocked'),
(8, '**** **** **** 6109', '2029-06-30', 'Active'),
(9, '**** **** **** 2478', '2028-03-31', 'Active'),
(10, '**** **** **** 9945', '2029-09-30', 'Active');

-- 6. FraudFlag (10 rows)
INSERT INTO FraudFlag (TransactionID, Reason, FlaggedOn, Reviewed) VALUES
(5, 'High value rapid transfer', '2026-01-18 16:10:05', 1),
(10, 'Repeated transfer within 1 minute to same account', '2026-01-18 16:11:02', 0),
(3, 'Unusual transfer timing', '2026-01-12 14:20:10', 1),
(9, 'Large ATM withdrawal outside home city', '2026-01-28 18:40:15', 0),
(8, 'New beneficiary transfer', '2026-01-25 17:05:20', 0),
(4, 'Large cash deposit alert', '2026-01-15 09:45:30', 1),
(2, 'Multiple failed PIN attempts prior to withdrawal', '2026-01-11 11:30:12', 1),
(6, 'Withdrawal near daily limit', '2026-01-20 12:00:05', 0),
(7, 'Cross-region deposit flag', '2026-01-22 15:30:40', 1),
(1, 'Initial high-value account funding', '2026-01-10 10:15:10', 1);


SELECT * From Customer
SELECT * From Account
SELECT * From [Transaction]
SELECT * From Branch
SELECT * From Card
SELECT * From FraudFlag
