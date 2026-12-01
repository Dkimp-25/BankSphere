using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Main
{
    public class MainModule
    {
        public static void Main(string[] args)
        {
            decimal demoDeposit = 5000m;
            if (args.Length > 0 && decimal.TryParse(args[0], out decimal parsedAmt))
                demoDeposit = parsedAmt;

            Console.WriteLine("""
                ==============================================
                  BankSphere - Sprint 2 OOP Entity Demo
                ==============================================
                """);

            // 1. Branch & Customer
            Branch branch = new(1, "Anna Nagar Main", "Chennai");
            Console.WriteLine(branch);

            Customer cust1 = new(1, "Arun", "Kumar", "arun.kumar@email.com", "NID1001");

            // 2. SavingsAccount & CheckingAccount (Polymorphism)
            SavingsAccount sav = new(1, cust1.CustomerID, 25000m, new DateOnly(2024, 1, 15), 0.04m);
            CheckingAccount chk = new(2, cust1.CustomerID, 10000m, new DateOnly(2024, 3, 10), 5000m);

            cust1.OpenAccount(sav);
            cust1.OpenAccount(chk);
            Console.WriteLine(cust1);

            sav.Deposit(demoDeposit, "Salary Credit");
            decimal interest = sav.ApplyMonthlyInterest();
            Console.WriteLine($"Savings Interest Credited: {interest:C} | {sav}");

            chk.Withdraw(13000m); // Uses 3000 from overdraft
            Console.WriteLine($"Checking After Overdraft Withdraw: {chk}");

            // 3. Transactions
            Transaction t1 = new(1, sav.AccountID, "Deposit", demoDeposit, DateTime.Now);
            TransferTransaction t2 = new(2, sav.AccountID, chk.AccountID, 2000m, DateTime.Now);
            Console.WriteLine(t1);
            Console.WriteLine(t2);

            // 4. Card & FraudFlag
            Card card = new(1, sav.AccountID, "**** **** **** 4821", new DateOnly(2028, 12, 31));
            card.Block();
            Console.WriteLine(card);

            FraudFlag flag = new(1, t2.TransactionID, "Rapid transfer check", DateTime.Now);
            flag.MarkReviewed();
            Console.WriteLine(flag);

            // 5. Summary
            StringBuilder summary = new();
            summary.AppendLine("\n--- Sprint 2 Summary ---");
            summary.AppendLine($"Customer: {cust1.FirstName} {cust1.LastName}");
            summary.AppendLine($"Total Linked Accounts: {cust1.Accounts.Count}");
            Console.WriteLine(summary.ToString());
        }
    }
}
