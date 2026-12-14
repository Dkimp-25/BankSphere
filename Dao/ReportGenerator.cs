using BankSphere.Entity;
using BankSphere.Services;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BankSphere.Dao
{
    public class ReportGenerator
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();
        private readonly Func<int, DateTime, DateTime, List<Transaction>> _getStatement;
        private readonly Func<List<FraudFlag>> _getUnreviewedFlags;

        // Constructor 1: Used by MainModule with SQL DAOs
        public ReportGenerator(ITransactionDao txnService, IFraudDetectionDao fraudService)
        {
            _getStatement = (accId, from, to) => txnService.GetStatement(accId, from, to);
            _getUnreviewedFlags = () => fraudService.GetUnreviewedFlags();
        }

        // Constructor 2: Used by Unit Tests with Service Implementations (ITransaction, IFraudDetection)
        public ReportGenerator(ITransaction txnService, IFraudDetection fraudService)
        {
            _getStatement = (accId, from, to) => txnService.GetStatement(accId, from, to);
            _getUnreviewedFlags = () => fraudService.GetUnreviewedFlags();
        }

        public void PrintAccountStatement(int accountId, DateTime from, DateTime to)
        {
            Console.WriteLine($"\n--- Statement for Account #{accountId} ---");
            var list = _getStatement(accountId, from, to);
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
            var flags = _getUnreviewedFlags();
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