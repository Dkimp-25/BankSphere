USE BankSphereDB;


-- 1. UNIQUE Constraint Test (Should FAIL: Duplicate NationalID)
INSERT INTO Customer (FirstName, LastName, Email, NationalID) 
VALUES ('Test', 'User', 'test.unique@email.com', 'NID1001');

-- 2. CHECK Constraint Test 1 (Should FAIL: Negative Balance)
INSERT INTO Account (CustomerID, AccountType, Balance, OpenedDate) 
VALUES (1, 'Savings', -100.00, '2026-02-01');

-- 3. CHECK Constraint Test 2 (Should FAIL: Zero Transaction Amount)
INSERT INTO [Transaction] (AccountID, TransactionType, Amount, TransactionDate) 
VALUES (1, 'Deposit', 0.00, GETDATE());

-- 4. FOREIGN KEY Constraint Test (Should FAIL: CustomerID 999 does not exist)
INSERT INTO Account (CustomerID, AccountType, Balance, OpenedDate) 
VALUES (999, 'Savings', 1000.00, '2026-02-01');

-- 5. DEFAULT Constraint Test (Should SUCCEED: Status defaults to 'Active')
INSERT INTO Account (CustomerID, AccountType, Balance, OpenedDate) 
VALUES (1, 'Savings', 5000.00, '2026-02-01');

SELECT TOP 1 * FROM Account ORDER BY AccountID DESC;

SELeCT * from Account

SELECT * FROM Customer

select * from [Transaction]

select * from Card