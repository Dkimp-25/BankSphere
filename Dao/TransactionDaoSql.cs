using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BankSphere.Dao
{
    public class TransactionDaoSql : ITransactionDao
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();
        private readonly IAccountDao _accountDao;
        private readonly IFraudDetectionDao _fraudDao;

        public TransactionDaoSql(IAccountDao accountDao, IFraudDetectionDao fraudDao)
        {
            _accountDao = accountDao;
            _fraudDao = fraudDao;
        }

        public Transaction Deposit(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Deposit amount must be > 0.");

            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                Account acc = GetAccountWithTxn(accountId, sqlTxn);
                if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

                acc.Deposit(amount);
                UpdateAccountWithTxn(acc, sqlTxn);

                Transaction txn = InsertTransaction(accountId, "Deposit", amount, null, sqlTxn);
                EvaluateFraudWithTxn(txn, sqlTxn);

                sqlTxn.Commit();
                return txn;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public Transaction Withdraw(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Withdrawal amount must be > 0.");

            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                Account acc = GetAccountWithTxn(accountId, sqlTxn);
                if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

                try { acc.Withdraw(amount); }
                catch (InvalidOperationException ex) { throw new InsufficientBalanceException(ex.Message); }

                UpdateAccountWithTxn(acc, sqlTxn);
                Transaction txn = InsertTransaction(accountId, "Withdrawal", amount, null, sqlTxn);
                EvaluateFraudWithTxn(txn, sqlTxn);

                sqlTxn.Commit();
                return txn;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public Transaction Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Transfer amount must be > 0.");
            if (fromAccountId == toAccountId) throw new ArgumentException("Source and destination accounts cannot be same.");

            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                Account fromAcc = GetAccountWithTxn(fromAccountId, sqlTxn);
                Account toAcc = GetAccountWithTxn(toAccountId, sqlTxn);

                if (fromAcc.Status != "Active") throw new AccountFrozenException($"Source Account #{fromAccountId} is {fromAcc.Status}.");
                if (toAcc.Status != "Active") throw new AccountFrozenException($"Destination Account #{toAccountId} is {toAcc.Status}.");

                try { fromAcc.Withdraw(amount); }
                catch (InvalidOperationException ex) { throw new InsufficientBalanceException(ex.Message); }

                toAcc.Deposit(amount);
                UpdateAccountWithTxn(fromAcc, sqlTxn);
                UpdateAccountWithTxn(toAcc, sqlTxn);

                Transaction txn = InsertTransaction(fromAccountId, "Transfer", amount, toAccountId, sqlTxn);
                EvaluateFraudWithTxn(txn, sqlTxn);

                sqlTxn.Commit();
                return txn;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public List<Transaction> GetStatement(int accountId, DateTime from, DateTime to)
        {
            _accountDao.GetAccountById(accountId);
            List<Transaction> list = new List<Transaction>();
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

        private Transaction InsertTransaction(int accountId, string type, decimal amount, int? relatedAccountId, SqlTransaction sqlTxn)
        {
            string sql = @"INSERT INTO [Transaction] (AccountID, TransactionType, Amount, TransactionDate, RelatedAccountID)
                           OUTPUT INSERTED.TransactionID
                           VALUES (@AccId, @Type, @Amount, @Date, @RelId)";
            DateTime now = DateTime.Now;
            using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
            cmd.Parameters.AddWithValue("@AccId", accountId);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@Date", now);
            cmd.Parameters.AddWithValue("@RelId", relatedAccountId.HasValue ? relatedAccountId.Value : DBNull.Value);

            int txnId = (int)cmd.ExecuteScalar();
            return new Transaction(txnId, accountId, type, amount, now, relatedAccountId);
        }

        private Account GetAccountWithTxn(int id, SqlTransaction sqlTxn) =>
            _accountDao is AccountDaoSql sqlDao ? sqlDao.GetAccountById(id, sqlTxn) : _accountDao.GetAccountById(id);

        private void UpdateAccountWithTxn(Account acc, SqlTransaction sqlTxn)
        {
            if (_accountDao is AccountDaoSql sqlDao) sqlDao.UpdateAccount(acc, sqlTxn);
            else _accountDao.UpdateAccount(acc);
        }

        private void EvaluateFraudWithTxn(Transaction txn, SqlTransaction sqlTxn)
        {
            if (_fraudDao is FraudDetectionDaoSql sqlDao) sqlDao.Evaluate(txn, sqlTxn);
            else _fraudDao.Evaluate(txn);
        }
    }
}