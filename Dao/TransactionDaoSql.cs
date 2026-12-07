using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class TransactionDaoSql : ITransactionService
    {
        private IAccountService _accountDao;
        private IFraudDetectionService _fraudDao;

        public TransactionDaoSql(IAccountService accountDao, IFraudDetectionService fraudDao)
        {
            _accountDao = accountDao;
            _fraudDao = fraudDao;
        }

        public Transaction Deposit(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Deposit amount must be > 0.");

            Account acc = _accountDao.GetAccountById(accountId);
            if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

            acc.Deposit(amount);
            _accountDao.UpdateAccount(acc);

            Transaction txn = InsertTransaction(accountId, "Deposit", amount, null);
            _fraudDao.Evaluate(txn);
            return txn;
        }

        public Transaction Withdraw(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Withdrawal amount must be > 0.");

            Account acc = _accountDao.GetAccountById(accountId);
            if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

            try { acc.Withdraw(amount); }
            catch (InvalidOperationException ex) { throw new InsufficientBalanceException(ex.Message); }

            _accountDao.UpdateAccount(acc);
            Transaction txn = InsertTransaction(accountId, "Withdrawal", amount, null);
            _fraudDao.Evaluate(txn);
            return txn;
        }

        public Transaction Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Transfer amount must be > 0.");
            if (fromAccountId == toAccountId) throw new ArgumentException("Source and destination accounts cannot be same.");

            Account fromAcc = _accountDao.GetAccountById(fromAccountId);
            Account toAcc = _accountDao.GetAccountById(toAccountId);

            if (fromAcc.Status != "Active") throw new AccountFrozenException($"Source Account #{fromAccountId} is {fromAcc.Status}.");
            if (toAcc.Status != "Active") throw new AccountFrozenException($"Destination Account #{toAccountId} is {toAcc.Status}.");

            try { fromAcc.Withdraw(amount); }
            catch (InvalidOperationException ex) { throw new InsufficientBalanceException(ex.Message); }

            toAcc.Deposit(amount);
            _accountDao.UpdateAccount(fromAcc);
            _accountDao.UpdateAccount(toAcc);

            Transaction txn = InsertTransaction(fromAccountId, "Transfer", amount, toAccountId);
            _fraudDao.Evaluate(txn);
            return txn;
        }

        public List<Transaction> GetStatement(int accountId, DateTime from, DateTime to)
        {
            _accountDao.GetAccountById(accountId);
            List<Transaction> list = new List<Transaction>();

            using SqlConnection conn = DBConnection.GetConnection();
            string sql = "SELECT * FROM [Transaction] WHERE AccountID = @AccId AND TransactionDate BETWEEN @From AND @To";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AccId", accountId);
            cmd.Parameters.AddWithValue("@From", from);
            cmd.Parameters.AddWithValue("@To", to);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int? relId = reader["RelatedAccountID"] == DBNull.Value ? null : (int)reader["RelatedAccountID"];
                list.Add(new Transaction(
                    (int)reader["TransactionID"],
                    (int)reader["AccountID"],
                    reader["TransactionType"].ToString()!,
                    (decimal)reader["Amount"],
                    (DateTime)reader["TransactionDate"],
                    relId
                ));
            }
            return list;
        }

        private Transaction InsertTransaction(int accountId, string type, decimal amount, int? relatedAccountId)
        {
            using SqlConnection conn = DBConnection.GetConnection();
            string sql = @"INSERT INTO [Transaction] (AccountID, TransactionType, Amount, TransactionDate, RelatedAccountID)
                           OUTPUT INSERTED.TransactionID
                           VALUES (@AccId, @Type, @Amount, @Date, @RelId)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AccId", accountId);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            cmd.Parameters.AddWithValue("@RelId", relatedAccountId.HasValue ? relatedAccountId.Value : DBNull.Value);

            int txnId = (int)cmd.ExecuteScalar();
            return new Transaction(txnId, accountId, type, amount, DateTime.Now, relatedAccountId);
        }
    }
}
