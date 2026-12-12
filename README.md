# BankSphere – Digital Banking Platform

A console-based Digital Banking Platform built using **C# (.NET 10)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server (`BankSphereDB`)**, complete with an automated **NUnit v5.0** unit test suite. BankSphere handles retail banking workflows including customer registration, Savings & Checking account management, validated deposits/withdrawals/transfers, payment card controls, automated fraud flagging, and executive account statements.

---

## Project Management & Links

- **Jira Scrum Board:** [BankSphere Jira Project](https://sece-team-roh77qjw.atlassian.net/jira/software/projects/BS/boards/5/timeline?atlOrigin=eyJpIjoiYmE3MWMxMTUzNmI4NDc3YTliZTE1MmVjYmI1MTE3MWYiLCJwIjoiaiJ9)
- **GitHub Repository:** [BankSphere GitHub Repo](https://github.com/Dkimp-25/BankSphere)

---

## Project Architecture & Folder Structure

```text
BankSphere/
├── BankSphere/                         # Main .NET 10 Console Application
│   ├── Database/
│   │   ├── BankSphereDB.sql            # 3NF DDL (6 tables + constraints) & DML (10 sample rows per table)
│   │   ├── VerifyConstraints.sql       # Positive & negative SQL test cases verifying all constraints
│   │   └── Database Diagrams/          # Crow's Foot ER Diagram of BankSphereDB
│   ├── Entity/
│   │   ├── Customer.cs                 # Customer entity with private fields, constructors & OpenAccount()
│   │   ├── Account.cs                  # Abstract base class with Deposit() & virtual Withdraw()
│   │   ├── SavingsAccount.cs           # Subclass supporting InterestRate & ApplyMonthlyInterest()
│   │   ├── CheckingAccount.cs          # Subclass overriding Withdraw() for OverdraftLimit
│   │   ├── Transaction.cs              # Transaction & TransferTransaction entities
│   │   ├── Branch.cs                   # Branch master entity
│   │   └── Card.cs                     # Card (Block, IsExpired) & FraudFlag (MarkReviewed) entities
│   ├── Exceptions/
│   │   └── BankSphereExceptions.cs     # 8 custom domain and infrastructure exceptions
│   ├── Dao/
│   │   ├── ICustomerDao.cs             # Customer DAO interface
│   │   ├── IAccountDao.cs              # Account DAO interface
│   │   ├── ITransactionDao.cs          # Transaction DAO interface
│   │   ├── ICardDao.cs                 # Card DAO interface
│   │   ├── IFraudDetectionDao.cs       # Fraud Detection DAO interface
│   │   ├── CustomerDaoSql.cs           # ADO.NET parameterized SQL implementation for Customer
│   │   ├── AccountDaoSql.cs            # ADO.NET parameterized SQL implementation for Account
│   │   ├── TransactionDaoSql.cs        # ADO.NET parameterized SQL implementation for Transaction
│   │   ├── CardDaoSql.cs               # ADO.NET parameterized SQL implementation for Card
│   │   ├── FraudDetectionDaoSql.cs     # ADO.NET parameterized SQL implementation for FraudFlag
│   │   └── ReportGenerator.cs          # Account statement, monthly volume, top spenders & fraud report generator
│   ├── Services/
│   │   ├── CustomerServiceImpl.cs      # In-memory ICustomerDao implementation (for unit testing)
│   │   ├── AccountServiceImpl.cs       # In-memory IAccountDao implementation (for unit testing)
│   │   ├── TransactionServiceImpl.cs   # In-memory ITransactionDao implementation (for unit testing)
│   │   ├── CardServiceImpl.cs          # In-memory ICardDao implementation (for unit testing)
│   │   └── FraudDetectionServiceImpl.cs# In-memory IFraudDetectionDao implementation (for unit testing)
│   ├── Util/
│   │   ├── PropertyUtil.cs             # Reads connection string from appsettings.json
│   │   └── DBConnection.cs             # Opens & manages SqlConnection with exception handling
│   ├── Main/
│   │   └── MainModule.cs               # Interactive 9-option menu-driven console application
│   ├── appsettings.json                # SQL Server connection string configuration
│   ├── global.json                     # .NET SDK / testing platform configuration
│   ├── .gitignore                      # Git ignore rules for .NET build artifacts
│   └── BankSphere.csproj
│
├── BankSphere.Tests/                   # NUnit v5.0 Unit Test Project (24 Passing Tests)
│   ├── AccountTests.cs                 # Savings/Checking withdrawal, overdraft, interest & status tests
│   ├── CustomerTests.cs                # Registration, duplicate National ID prevention & CRUD tests
│   ├── TransactionTests.cs             # Data-driven amount validation, transfers & statement range tests
│   ├── CardTests.cs                    # Card issuance, blocking, expiry & authorization tests
│   ├── FraudAndReportTests.cs          # Rapid transfer detection, high-value flags, review & report tests
│   ├── global.json                     # Microsoft.Testing.Platform runner configuration
│   └── BankSphere.Tests.csproj
│
├── README.md                           # Complete project documentation
└── BankSphere.slnx                     # Visual Studio / .NET Solution file