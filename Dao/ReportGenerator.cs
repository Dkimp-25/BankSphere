using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class ReportGenerator
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();
        private ITransactionDao _txnService;
        private IFraudDetectionDao _fraudService;

        public ReportGenerator(ITransactionDao txnService, IFraudDetectionDao fraudService)
        {
            _txnService = txnService;
            _fraudService = fraudService;
        }

        public void PrintAccountStatement(int accountId, DateTime from, DateTime to)
        {
            Console.WriteLine($"\n--- Statement for Account #{accountId} ---");
            var list = _txnService.GetStatement(accountId, from, to);
            if (list.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }
            foreach (var t in list)
            {
                Console.WriteLine(t);
            }
        }

        public void PrintMonthlyVolume()
        {
            Console.WriteLine("\n--- Monthly Transaction Volume ---");
            string sql = @"SELECT FORMAT(TransactionDate, 'yyyy-MM') AS MonthYear,
                                  TransactionType,
                                  COUNT(*) AS TotalTxns,
                                  SUM(Amount) AS TotalAmount
                           FROM [Transaction]
                           GROUP BY FORMAT(TransactionDate, 'yyyy-MM'), TransactionType
                           ORDER BY MonthYear DESC";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Month: {reader["MonthYear"]} | Type: {reader["TransactionType"]} | Count: {reader["TotalTxns"]} | Total: Rs.{reader["TotalAmount"]}");
            }
        }

        public void PrintTopSpenders()
        {
            Console.WriteLine("\n--- Top Spenders (Withdrawals & Transfers) ---");
            string sql = @"SELECT TOP 5 c.CustomerID, c.FirstName, c.LastName, SUM(t.Amount) AS TotalSpent
                           FROM Customer c
                           JOIN Account a ON c.CustomerID = a.CustomerID
                           JOIN [Transaction] t ON a.AccountID = t.AccountID
                           WHERE t.TransactionType IN ('Withdrawal', 'Transfer')
                           GROUP BY c.CustomerID, c.FirstName, c.LastName
                           ORDER BY TotalSpent DESC";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Customer #{reader["CustomerID"]}: {reader["FirstName"]} {reader["LastName"]} | Total Spent: Rs.{reader["TotalSpent"]}");
            }
        }

        public void PrintUnreviewedFraudFlags()
        {
            Console.WriteLine("\n--- Unreviewed Fraud Flags ---");
            var flags = _fraudService.GetUnreviewedFlags();
            if (flags.Count == 0)
            {
                Console.WriteLine("No unreviewed fraud flags.");
                return;
            }
            foreach (var f in flags)
            {
                Console.WriteLine(f);
            }
        }
    }
}
