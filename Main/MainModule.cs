using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BankSphere.Main
{
    public class MainModule
    {
        public static void Main(string[] args)
        {
            ICustomerDao customerService = new CustomerDaoSql();
            IAccountDao accountService = new AccountDaoSql();
            IFraudDetectionDao fraudService = new FraudDetectionDaoSql();
            ITransactionDao txnService = new TransactionDaoSql(accountService, fraudService);
            ICardDao cardService = new CardDaoSql(accountService, fraudService);
            ReportGenerator report = new ReportGenerator(txnService, fraudService);

            while (true)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("   BankSphere - Main Menu");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Customer operations");
                Console.WriteLine("2. Account operations");
                Console.WriteLine("3. Transaction operations");
                Console.WriteLine("4. Card operations");
                Console.WriteLine("5. Fraud Detection operations");
                Console.WriteLine("6. Database Context operations");
                Console.WriteLine("7. Report Generator operations");
                Console.WriteLine("8. Domain operations (Entity methods)");
                Console.WriteLine("9. Reports");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            CustomerMenu(customerService);
                            break;
                        case "2":
                            AccountMenu(accountService);
                            break;
                        case "3":
                            TransactionMenu(txnService);
                            break;
                        case "4":
                            CardMenu(cardService);
                            break;
                        case "5":
                            FraudMenu(fraudService);
                            break;
                        case "6":
                            DatabaseContextMenu();
                            break;
                        case "7":
                            ReportGeneratorOpsMenu(report);
                            break;
                        case "8":
                            DomainOperationsMenu(accountService, fraudService);
                            break;
                        case "9":
                            ReportsMenu(report);
                            break;
                        case "0":
                            Console.WriteLine("Exiting BankSphere. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error]: {ex.Message}");
                }
            }
        }

        // 1. Customer operations
        static void CustomerMenu(ICustomerDao service)
        {
            Console.WriteLine("\n--- Customer Operations ---");
            Console.WriteLine("1. Get Customer By Id");
            Console.WriteLine("2. Get Customer By National Id");
            Console.WriteLine("3. Register Customer");
            Console.WriteLine("4. Update Customer");
            Console.WriteLine("5. Delete Customer");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Customer ID: ");
                    int id = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(service.GetCustomerById(id));
                    break;
                case "2":
                    Console.Write("National ID: ");
                    string nid = Console.ReadLine()!;
                    Console.WriteLine(service.GetCustomerByNationalId(nid));
                    break;
                case "3":
                    Console.Write("First Name: "); string fn = Console.ReadLine()!;
                    Console.Write("Last Name: "); string ln = Console.ReadLine()!;
                    Console.Write("Email: "); string email = Console.ReadLine()!;
                    Console.Write("National ID: "); string newNid = Console.ReadLine()!;
                    Console.WriteLine("Registered: " + service.RegisterCustomer(new Customer(0, fn, ln, email, newNid)));
                    break;
                case "4":
                    Console.Write("Customer ID to Update: "); int uid = int.Parse(Console.ReadLine()!);
                    Console.Write("New First Name: "); string ufn = Console.ReadLine()!;
                    Console.Write("New Last Name: "); string uln = Console.ReadLine()!;
                    Console.Write("New Email: "); string uemail = Console.ReadLine()!;
                    bool updated = service.UpdateCustomer(new Customer(uid, ufn, uln, uemail, ""));
                    Console.WriteLine(updated ? "Customer Updated." : "Update Failed.");
                    break;
                case "5":
                    Console.Write("Customer ID to Delete: "); int did = int.Parse(Console.ReadLine()!);
                    bool deleted = service.DeleteCustomer(did);
                    Console.WriteLine(deleted ? "Customer Deleted." : "Delete Failed.");
                    break;
            }
        }

        // 2. Account operations
        static void AccountMenu(IAccountDao service)
        {
            Console.WriteLine("\n--- Account Operations ---");
            Console.WriteLine("1. Get Account By Id");
            Console.WriteLine("2. Get Accounts By Customer Id");
            Console.WriteLine("3. Open Account");
            Console.WriteLine("4. Update Account");
            Console.WriteLine("5. Close Account");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Account ID: ");
                    Console.WriteLine(service.GetAccountById(int.Parse(Console.ReadLine()!)));
                    break;
                case "2":
                    Console.Write("Customer ID: ");
                    var list = service.GetAccountsByCustomerId(int.Parse(Console.ReadLine()!));
                    foreach (var a in list) Console.WriteLine(a);
                    break;
                case "3":
                    Console.Write("Customer ID: "); int cid = int.Parse(Console.ReadLine()!);
                    Console.Write("Account Type (Savings/Checking): "); string type = (Console.ReadLine() ?? "").Trim();
                    if (!type.Equals("Savings", StringComparison.OrdinalIgnoreCase) &&
                        !type.Equals("Checking", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ArgumentException("Account Type must be 'Savings' or 'Checking'.");
                    }
                    Console.Write("Initial Balance: "); decimal bal = decimal.Parse(Console.ReadLine()!);
                    Account acc = type.Equals("Checking", StringComparison.OrdinalIgnoreCase)
                        ? new CheckingAccount(0, cid, bal, DateOnly.FromDateTime(DateTime.Today), 5000m)
                        : new SavingsAccount(0, cid, bal, DateOnly.FromDateTime(DateTime.Today), 0.04m);
                    Console.WriteLine("Opened: " + service.OpenAccount(acc));
                    break;
                case "4":
                    Console.Write("Account ID to Update: "); int uAccId = int.Parse(Console.ReadLine()!);
                    Account existing = service.GetAccountById(uAccId);
                    Console.Write("New Status (Active/Frozen/Closed): "); string newStatus = (Console.ReadLine() ?? "").Trim();
                    if (newStatus.Equals("Active", StringComparison.OrdinalIgnoreCase)) existing.Status = "Active";
                    else if (newStatus.Equals("Frozen", StringComparison.OrdinalIgnoreCase)) existing.Status = "Frozen";
                    else if (newStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase)) existing.Status = "Closed";
                    else throw new ArgumentException("Status must be 'Active', 'Frozen', or 'Closed'.");
                    Console.WriteLine(service.UpdateAccount(existing) ? "Account Updated." : "Update Failed.");
                    break;
                case "5":
                    Console.Write("Account ID to Close: "); int cAccId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(service.CloseAccount(cAccId) ? "Account Closed." : "Close Failed.");
                    break;
            }
        }

        // 3. Transaction operations
        static void TransactionMenu(ITransactionDao service)
        {
            Console.WriteLine("\n--- Transaction Operations ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Transfer");
            Console.WriteLine("4. Get Statement");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Account ID: "); int dId = int.Parse(Console.ReadLine()!);
                    Console.Write("Amount: "); decimal dAmt = decimal.Parse(Console.ReadLine()!);
                    Console.WriteLine("Success: " + service.Deposit(dId, dAmt));
                    break;
                case "2":
                    Console.Write("Account ID: "); int wId = int.Parse(Console.ReadLine()!);
                    Console.Write("Amount: "); decimal wAmt = decimal.Parse(Console.ReadLine()!);
                    Console.WriteLine("Success: " + service.Withdraw(wId, wAmt));
                    break;
                case "3":
                    Console.Write("From Account ID: "); int fromId = int.Parse(Console.ReadLine()!);
                    Console.Write("To Account ID: "); int toId = int.Parse(Console.ReadLine()!);
                    Console.Write("Amount: "); decimal tAmt = decimal.Parse(Console.ReadLine()!);
                    Console.WriteLine("Success: " + service.Transfer(fromId, toId, tAmt));
                    break;
                case "4":
                    Console.Write("Account ID: "); int sId = int.Parse(Console.ReadLine()!);
                    var txns = service.GetStatement(sId, DateTime.Now.AddYears(-2), DateTime.Now.AddDays(1));
                    foreach (var t in txns) Console.WriteLine(t);
                    break;
            }
        }

        // 4. Card operations
        static void CardMenu(ICardDao service)
        {
            Console.WriteLine("\n--- Card Operations ---");
            Console.WriteLine("1. Get Cards By Account Id");
            Console.WriteLine("2. Issue Card");
            Console.WriteLine("3. Block Card");
            Console.WriteLine("4. Authorize");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Account ID: ");
                    var cards = service.GetCardsByAccountId(int.Parse(Console.ReadLine()!));
                    foreach (var c in cards) Console.WriteLine(c);
                    break;
                case "2":
                    Console.Write("Account ID: "); int accId = int.Parse(Console.ReadLine()!);
                    Console.Write("Masked Card Number (e.g., **** **** **** 8888): "); string mask = Console.ReadLine()!;
                    Console.WriteLine("Issued: " + service.IssueCard(new Card(0, accId, mask, DateOnly.FromDateTime(DateTime.Today.AddYears(3)))));
                    break;
                case "3":
                    Console.Write("Card ID to Block: ");
                    Console.WriteLine(service.BlockCard(int.Parse(Console.ReadLine()!)) ? "Card Blocked." : "Card not found.");
                    break;
                case "4":
                    Console.Write("Card ID: "); int cardId = int.Parse(Console.ReadLine()!);
                    Console.Write("Payment Amount: "); decimal amt = decimal.Parse(Console.ReadLine()!);
                    Console.WriteLine(service.Authorize(cardId, amt) ? "Payment Authorized!" : "Authorization Failed.");
                    break;
            }
        }

        // 5. Fraud Detection operations
        static void FraudMenu(IFraudDetectionDao service)
        {
            Console.WriteLine("\n--- Fraud Detection Operations ---");
            Console.WriteLine("1. Evaluate");
            Console.WriteLine("2. Get Unreviewed Flags");
            Console.WriteLine("3. Review Flag");
            Console.WriteLine("4. Get Reviewed Flags");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Transaction ID: "); int tid = int.Parse(Console.ReadLine()!);
                    Console.Write("Account ID: "); int aid = int.Parse(Console.ReadLine()!);
                    Console.Write("Transaction Type (Transfer/Withdrawal): "); string type = Console.ReadLine()!;
                    Console.Write("Amount: "); decimal amt = decimal.Parse(Console.ReadLine()!);
                    var flag = service.Evaluate(new Transaction(tid, aid, type, amt, DateTime.Now));
                    Console.WriteLine(flag != null ? "Fraud Flagged: " + flag : "No fraud detected.");
                    break;
                case "2":
                    var flags = service.GetUnreviewedFlags();
                    foreach (var f in flags) Console.WriteLine(f);
                    break;
                case "3":
                    Console.Write("Flag ID to Mark Reviewed: ");
                    Console.WriteLine(service.ReviewFlag(int.Parse(Console.ReadLine()!)) ? "Flag Marked Reviewed." : "Flag not found or already reviewed.");
                    break;
                case "4":
                    var reviewed = service.GetReviewedFlags();
                    if (reviewed.Count == 0) Console.WriteLine("No reviewed flags found.");
                    foreach (var f in reviewed) Console.WriteLine(f);
                    break;
            }
        }

        // 6. Database Context operations
        static void DatabaseContextMenu()
        {
            Console.WriteLine("\n--- Database Context Operations ---");
            Console.WriteLine("1. Test Connection & Table Row Counts");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            if (sub == "1")
            {
                using SqlConnection conn = DBConnection.GetConnection();
                Console.WriteLine("Connected to Database: " + conn.Database + " | State: " + conn.State);
                string[] tables = { "Customer", "Account", "[Transaction]", "Branch", "Card", "FraudFlag" };
                foreach (var t in tables)
                {
                    using SqlCommand cmd = new SqlCommand($"SELECT COUNT(*) FROM {t}", conn);
                    Console.WriteLine($"Table {t}: {cmd.ExecuteScalar()} rows");
                }
            }
        }

        // 7. Report Generator operations
        static void ReportGeneratorOpsMenu(ReportGenerator report)
        {
            Console.WriteLine("\n--- Report Generator Operations ---");
            Console.WriteLine("1. Print Account Statement");
            Console.WriteLine("2. Print Monthly Volume");
            Console.WriteLine("3. Print Top Spenders");
            Console.WriteLine("4. Print Unreviewed Fraud Flags");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Account ID: "); int id = int.Parse(Console.ReadLine()!);
                    report.PrintAccountStatement(id, DateTime.Now.AddYears(-2), DateTime.Now.AddDays(1));
                    break;
                case "2":
                    report.PrintMonthlyVolume();
                    break;
                case "3":
                    report.PrintTopSpenders();
                    break;
                case "4":
                    report.PrintUnreviewedFraudFlags();
                    break;
            }
        }

        // 8. Domain operations (Entity methods)
        static void DomainOperationsMenu(IAccountDao accountService, IFraudDetectionDao fraudService)
        {
            Console.WriteLine("\n--- Domain Operations (Entity Methods) ---");
            Console.WriteLine("1. Savings Account - Apply Monthly Interest");
            Console.WriteLine("2. Checking Account - Withdraw with Overdraft");
            Console.WriteLine("3. Card - Block & Check Expiry");
            Console.WriteLine("4. Fraud Flag - Mark Reviewed");
            Console.Write("Select sub-option: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Enter Savings Account ID: ");
                    int savId = int.Parse(Console.ReadLine()!);
                    Account acc1 = accountService.GetAccountById(savId);
                    if (acc1 is SavingsAccount sav)
                    {
                        decimal interest = sav.ApplyMonthlyInterest();
                        accountService.UpdateAccount(sav); // Saves new balance to SQL DB!
                        Console.WriteLine($"Applied Interest: Rs.{interest} | Updated: {sav}");
                    }
                    else
                    {
                        Console.WriteLine("Selected account is not a Savings Account.");
                    }
                    break;

                case "2":
                    Console.Write("Enter Checking Account ID: ");
                    int chkId = int.Parse(Console.ReadLine()!);
                    Account acc2 = accountService.GetAccountById(chkId);
                    if (acc2 is CheckingAccount chk)
                    {
                        Console.Write("Withdraw Amount: ");
                        decimal amt = decimal.Parse(Console.ReadLine()!);
                        chk.Withdraw(amt);
                        accountService.UpdateAccount(chk); // Saves new balance to SQL DB!
                        Console.WriteLine("Withdraw Successful | Updated: " + chk);
                    }
                    else
                    {
                        Console.WriteLine("Selected account is not a Checking Account.");
                    }
                    break;

                case "3":
                    Console.Write("Enter Card Masked Number (e.g., **** **** **** 1234): ");
                    string mask = Console.ReadLine()!;
                    Console.Write("Expiry Year (e.g., 2028): ");
                    int yr = int.Parse(Console.ReadLine()!);
                    Card card = new Card(0, 1, mask, new DateOnly(yr, 12, 31));
                    Console.WriteLine("Before Block -> Expired: " + card.IsExpired() + " | Status: " + card.Status);
                    card.Block();
                    Console.WriteLine("After Block  -> Status: " + card.Status);
                    break;

                case "4":
                    Console.Write("Enter Flag ID to Mark Reviewed: ");
                    int flagId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(fraudService.ReviewFlag(flagId) ? "Flag Marked Reviewed in DB!" : "Flag not found or already reviewed.");
                    break;
            }
        }

        // 9. Reports
        static void ReportsMenu(ReportGenerator report)
        {
            Console.WriteLine("\n--- Reports ---");
            Console.WriteLine("1. Account Statements");
            Console.WriteLine("2. Monthly Volume");
            Console.WriteLine("3. Top Spenders");
            Console.WriteLine("4. Unreviewed Fraud Flags");
            Console.Write("Select report: ");
            string? sub = Console.ReadLine();

            switch (sub)
            {
                case "1":
                    Console.Write("Account ID: "); int id = int.Parse(Console.ReadLine()!);
                    report.PrintAccountStatement(id, DateTime.Now.AddYears(-2), DateTime.Now.AddDays(1));
                    break;
                case "2":
                    report.PrintMonthlyVolume();
                    break;
                case "3":
                    report.PrintTopSpenders();
                    break;
                case "4":
                    report.PrintUnreviewedFraudFlags();
                    break;
            }
        }
    }
}