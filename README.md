# BankSphere – Digital Banking Platform

A console-based Digital Banking Platform built using **C# (.NET 10)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server (`BankSphereDB`)**, complete with an automated **NUnit & Moq** test suite (**31 Passing Tests**, **68.9% Line Coverage**). BankSphere handles retail banking workflows including customer registration, Savings & Checking account management, ACID-compliant deposits/withdrawals/transfers, payment card controls, automated fraud flagging, and executive account statements.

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
│   │   ├── CustomerDaoSql.cs           # ADO.NET parameterized SQL implementation with SqlTransaction
│   │   ├── AccountDaoSql.cs            # ADO.NET parameterized SQL implementation with SqlTransaction
│   │   ├── TransactionDaoSql.cs        # Atomic transfer & transaction DAO with SqlTransaction rollback
│   │   ├── CardDaoSql.cs               # Card issuance & authorization DAO with SqlTransaction rollback
│   │   ├── FraudDetectionDaoSql.cs     # Automated fraud rule evaluation & review DAO with SqlTransaction
│   │   └── ReportGenerator.cs          # Account statement, monthly volume, top spenders & fraud report generator
│   ├── Services/
│   │   ├── ICustomer.cs                # Customer service interface
│   │   ├── IAccount.cs                 # Account service interface
│   │   ├── ITransaction.cs             # Transaction service interface
│   │   ├── ICard.cs                    # Card service interface
│   │   ├── IFraudDetection.cs          # Fraud detection service interface
│   │   ├── CustomerServiceImpl.cs      # Customer business logic implementation (ICustomer)
│   │   ├── AccountServiceImpl.cs       # Account business logic implementation (IAccount)
│   │   ├── TransactionServiceImpl.cs   # Transaction business logic implementation (ITransaction)
│   │   ├── CardServiceImpl.cs          # Card business logic implementation (ICard)
│   │   └── FraudDetectionServiceImpl.cs# Fraud detection business logic implementation (IFraudDetection)
│   ├── Util/
│   │   ├── PropertyUtil.cs             # Reads connection string from appsettings.json
│   │   └── DBConnection.cs             # Opens & manages SqlConnection with exception handling
│   ├── Main/
│   │   └── MainModule.cs               # Interactive 9-option menu-driven console applicat# BankSphere – Digital Banking Platform

A console-based Digital Banking Platform built using **C# (.NET 10)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server (`BankSphereDB`)**, complete with an automated **NUnit & Moq** test suite (**31 Passing Tests**, **68.9% Line Coverage**). BankSphere handles retail banking workflows including customer registration, Savings & Checking account management, ACID-compliant deposits/withdrawals/transfers, payment card controls, automated fraud flagging, and executive account statements.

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
│   │   ├── CustomerDaoSql.cs           # ADO.NET parameterized SQL implementation with SqlTransaction
│   │   ├── AccountDaoSql.cs            # ADO.NET parameterized SQL implementation with SqlTransaction
│   │   ├── TransactionDaoSql.cs        # Atomic transfer & transaction DAO with SqlTransaction rollback
│   │   ├── CardDaoSql.cs               # Card issuance & authorization DAO with SqlTransaction rollback
│   │   ├── FraudDetectionDaoSql.cs     # Automated fraud rule evaluation & review DAO with SqlTransaction
│   │   └── ReportGenerator.cs          # Account statement, monthly volume, top spenders & fraud report generator
│   ├── Services/
│   │   ├── ICustomer.cs                # Customer service interface
│   │   ├── IAccount.cs                 # Account service interface
│   │   ├── ITransaction.cs             # Transaction service interface
│   │   ├── ICard.cs                    # Card service interface
│   │   ├── IFraudDetection.cs          # Fraud detection service interface
│   │   ├── CustomerServiceImpl.cs      # Customer business logic implementation (ICustomer)
│   │   ├── AccountServiceImpl.cs       # Account business logic implementation (IAccount)
│   │   ├── TransactionServiceImpl.cs   # Transaction business logic implementation (ITransaction)
│   │   ├── CardServiceImpl.cs          # Card business logic implementation (ICard)
│   │   └── FraudDetectionServiceImpl.cs# Fraud detection business logic implementation (IFraudDetection)
│   ├── Util/
│   │   ├── PropertyUtil.cs             # Reads connection string from appsettings.json
│   │   └── DBConnection.cs             # Opens & manages SqlConnection with exception handling
│   ├── Main/
│   │   └── MainModule.cs               # Interactive 9-option menu-driven console application
│   ├── appsettings.json                # Production SQL Server connection string (BankSphereDB)
│   ├── global.json                     # .NET SDK / testing platform configuration
│   ├── .gitignore                      # Git ignore rules for .NET build artifacts
│   └── BankSphere.csproj
│
├── BankSphere.Tests/                   # NUnit & Moq Automated Test Project (31 Passing Tests)
│   ├── Database/
│   │   └── TestDB/
│   │       └── TestDB.sql              # Isolated test database DDL schema script for integration tests
│   ├── AccountTests.cs                 # Savings/Checking withdrawal, overdraft, interest & status tests
│   ├── CustomerTests.cs                # Registration, duplicate National ID prevention & CRUD tests
│   ├── TransactionTests.cs             # Data-driven amount validation, transfers & statement range tests
│   ├── CardTests.cs                    # Card issuance, blocking, expiry & authorization tests
│   ├── FraudAndReportTests.cs          # Rapid transfer detection, high-value flags, review & report tests
│   ├── MoqServiceTests.cs              # Isolated service verification tests using Moq (Mock<IAccount>, Mock<IFraudDetection>)
│   ├── SqlDaoIntegrationTests.cs       # End-to-end ADO.NET integration tests against BankSphereTestDB
│   ├── appsettings.json                # Isolated Test SQL Server connection string (BankSphereTestDB)
│   ├── global.json                     # Microsoft.Testing.Platform runner configuration
│   └── BankSphere.Tests.csproj
│
├── README.md                           # Complete project documentation
└── BankSphere.slnx                     # Visual Studio / .NET Solution fileion
│   ├── appsettings.json                # Production SQL Server connection string (BankSphereDB)
│   ├── global.json                     # .NET SDK / testing platform configuration
│   ├── .gitignore                      # Git ignore rules for .NET build artifacts
│   └── BankSphere.csproj
│
├── BankSphere.Tests/                   # NUnit & Moq Automated Test Project (31 Passing Tests)
│   ├── Database/
│   │   └── BankSphereTestDB.sql        # Isolated test database DDL schema script for integration tests
│   ├── AccountTests.cs                 # Savings/Checking withdrawal, overdraft, interest & status tests
│   ├── CustomerTests.cs                # Registration, duplicate National ID prevention & CRUD tests
│   ├── TransactionTests.cs             # Data-driven amount validation, transfers & statement range tests
│   ├── CardTests.cs                    # Card issuance, blocking, expiry & authorization tests
│   ├── FraudAndReportTests.cs          # Rapid transfer detection, high-value flags, review & report tests
│   ├── MoqServiceTests.cs              # Isolated service verification tests using Moq (Mock<IAccount>, Mock<IFraudDetection>)
│   ├── SqlDaoIntegrationTests.cs       # End-to-end ADO.NET integration tests against BankSphereTestDB
│   ├── appsettings.json                # Isolated Test SQL Server connection string (BankSphereTestDB)
│   ├── global.json                     # Microsoft.Testing.Platform runner configuration
│   └── BankSphere.Tests.csproj
│
├── README.md                           # Complete project documentation
└── BankSphere.slnx                     # Visual Studio / .NET Solution file