# BankSphere – Digital Banking Platform

A console-based Digital Banking Platform built using **C# (.NET 10)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server (`BankSphereDB`)**. BankSphere handles retail banking workflows including customer registration, Savings & Checking account management, validated deposits/withdrawals/transfers, payment card controls, automated fraud flagging, and account statements.

---

## Project Management & Links

* **Jira Scrum Board:** [BankSphere Jira Project](https://sece-team-roh77qjw.atlassian.net/jira/software/projects/BS/boards/5/timeline?atlOrigin=eyJpIjoiYmE3MWMxMTUzNmI4NDc3YTliZTE1MmVjYmI1MTE3MWYiLCJwIjoiaiJ9)
* **GitHub Repository:** [BankSphere GitHub Repo](https://github.com/Dkimp-25/BankSphere)

---

## Project Architecture & Folder Structure

```text
BankSphere/
├── Database/
│   ├── BankSphereDB.sql            # 3NF DDL (6 tables + constraints) & DML (10 sample rows per table)
│   ├── VerifyConstraints.sql       # Positive & negative SQL test cases verifying all constraints
│   └── Database Diagrams/          # Crow's Foot ER Diagram of BankSphereDB
├── Entity/
│   ├── Customer.cs                 # Customer entity with private fields, constructors & OpenAccount()
│   ├── Account.cs                  # Abstract base class with Deposit() & virtual Withdraw()
│   ├── SavingsAccount.cs           # Subclass supporting InterestRate & ApplyMonthlyInterest()
│   ├── CheckingAccount.cs          # Subclass overriding Withdraw() for OverdraftLimit
│   ├── Transaction.cs              # Transaction & TransferTransaction entities
│   ├── Branch.cs                   # Branch master entity
│   └── Card.cs                     # Card (Block, IsExpired) & FraudFlag (MarkReviewed) entities
├── Exceptions/
│   └── BankSphereExceptions.cs     # 8 custom domain and infrastructure exceptions
├── Dao/
│   ├── IServices.cs                # Service interfaces (Customer, Account, Transaction, Card, Fraud)
│   ├── CustomerServiceImpl.cs      # In-memory customer service implementation
│   ├── AccountServiceImpl.cs       # In-memory account service implementation
│   ├── TransactionServiceImpl.cs   # In-memory transaction service implementation
│   ├── CardServiceImpl.cs          # In-memory card service implementation
│   ├── FraudDetectionServiceImpl.cs# In-memory fraud evaluation service
│   ├── CustomerDaoSql.cs           # ADO.NET parameterized SQL implementation for Customer
│   ├── AccountDaoSql.cs            # ADO.NET parameterized SQL implementation for Account
│   ├── TransactionDaoSql.cs        # ADO.NET parameterized SQL implementation for Transaction
│   ├── CardDaoSql.cs               # ADO.NET parameterized SQL implementation for Card
│   ├── FraudDetectionDaoSql.cs     # ADO.NET parameterized SQL implementation for FraudFlag
│   └── ReportGenerator.cs          # Account statement & unreviewed fraud flag report generator
├── Util/
│   ├── PropertyUtil.cs             # Reads connection string from appsettings.json
│   └── DBConnection.cs             # Opens & manages SqlConnection with exception handling
├── Main/
│   └── MainModule.cs               # Interactive menu-driven console application
├── appsettings.json                # SQL Server connection string configuration
├── .gitignore                      # Git ignore rules for .NET build artifacts
└── README.md                       # Complete project documentation