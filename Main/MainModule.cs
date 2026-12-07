using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Main
{
    public class MainModule
    {
        public static void Main(string[] args)
        {
            ICustomerService customerService = new CustomerDaoSql();
            IAccountService accountService = new AccountDaoSql();
            IFraudDetectionService fraudService = new FraudDetectionDaoSql();
            ITransactionService txnService = new TransactionDaoSql(accountService, fraudService);
            ICardService cardService = new CardDaoSql(accountService);
            ReportGenerator report = new ReportGenerator(txnService, fraudService);

            while (true)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("   BankSphere - Digital Banking System");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Register New Customer");
                Console.WriteLine("2. View Customer by ID");
                Console.WriteLine("3. Open New Account (Savings/Checking)");
                Console.WriteLine("4. View Accounts by Customer ID");
                Console.WriteLine("5. Deposit Amount");
                Console.WriteLine("6. Withdraw Amount");
                Console.WriteLine("7. Transfer Funds");
                Console.WriteLine("8. Issue / Block Card");
                Console.WriteLine("9. View Statement & Unreviewed Fraud Flags");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("First Name: "); string fn = Console.ReadLine()!;
                            Console.Write("Last Name: "); string ln = Console.ReadLine()!;
                            Console.Write("Email: "); string email = Console.ReadLine()!;
                            Console.Write("National ID: "); string nid = Console.ReadLine()!;
                            var c = customerService.RegisterCustomer(new Customer(0, fn, ln, email, nid));
                            Console.WriteLine("Success! Registered: " + c);
                            break;

                        case "2":
                            Console.Write("Enter Customer ID: ");
                            int cid = int.Parse(Console.ReadLine()!);
                            Console.WriteLine(customerService.GetCustomerById(cid));
                            break;

                        case "3":
                            Console.Write("Customer ID: "); int accCustId = int.Parse(Console.ReadLine()!);
                            Console.Write("Account Type (Savings/Checking): "); string type = Console.ReadLine()!;
                            Console.Write("Initial Balance: "); decimal bal = decimal.Parse(Console.ReadLine()!);
                            Account newAcc = type == "Checking"
                                ? new CheckingAccount(0, accCustId, bal, DateOnly.FromDateTime(DateTime.Today), 5000m)
                                : new SavingsAccount(0, accCustId, bal, DateOnly.FromDateTime(DateTime.Today), 0.04m);
                            var createdAcc = accountService.OpenAccount(newAcc);
                            Console.WriteLine("Account Opened: " + createdAcc);
                            break;

                        case "4":
                            Console.Write("Enter Customer ID: ");
                            int searchCid = int.Parse(Console.ReadLine()!);
                            var accounts = accountService.GetAccountsByCustomerId(searchCid);
                            foreach (var a in accounts) Console.WriteLine(a);
                            break;

                        case "5":
                            Console.Write("Account ID: "); int depAccId = int.Parse(Console.ReadLine()!);
                            Console.Write("Deposit Amount: "); decimal depAmt = decimal.Parse(Console.ReadLine()!);
                            var depTxn = txnService.Deposit(depAccId, depAmt);
                            Console.WriteLine("Deposit Successful: " + depTxn);
                            break;

                        case "6":
                            Console.Write("Account ID: "); int witAccId = int.Parse(Console.ReadLine()!);
                            Console.Write("Withdraw Amount: "); decimal witAmt = decimal.Parse(Console.ReadLine()!);
                            var witTxn = txnService.Withdraw(witAccId, witAmt);
                            Console.WriteLine("Withdrawal Successful: " + witTxn);
                            break;

                        case "7":
                            Console.Write("From Account ID: "); int fromId = int.Parse(Console.ReadLine()!);
                            Console.Write("To Account ID: "); int toId = int.Parse(Console.ReadLine()!);
                            Console.Write("Transfer Amount: "); decimal trAmt = decimal.Parse(Console.ReadLine()!);
                            var trTxn = txnService.Transfer(fromId, toId, trAmt);
                            Console.WriteLine("Transfer Successful: " + trTxn);
                            break;

                        case "8":
                            Console.Write("1. Issue Card  |  2. Block Card: ");
                            string? cardOpt = Console.ReadLine();
                            if (cardOpt == "1")
                            {
                                Console.Write("Account ID: "); int cAccId = int.Parse(Console.ReadLine()!);
                                Console.Write("Masked Card No (e.g., **** **** **** 9999): "); string mask = Console.ReadLine()!;
                                var card = cardService.IssueCard(new Card(0, cAccId, mask, DateOnly.FromDateTime(DateTime.Today.AddYears(3))));
                                Console.WriteLine("Card Issued: " + card);
                            }
                            else
                            {
                                Console.Write("Card ID to Block: "); int blockId = int.Parse(Console.ReadLine()!);
                                Console.WriteLine(cardService.BlockCard(blockId) ? "Card Blocked." : "Card not found.");
                            }
                            break;

                        case "9":
                            Console.Write("Account ID for Statement: "); int stAccId = int.Parse(Console.ReadLine()!);
                            report.PrintAccountStatement(stAccId, DateTime.Now.AddYears(-2), DateTime.Now.AddDays(1));
                            report.PrintUnreviewedFraudFlags();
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
    }
}