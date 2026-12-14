using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BankSphere.Dao
{
    public class AccountDaoSql : IAccountDao
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();

        public Account OpenAccount(Account account)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string sql = @"INSERT INTO Account (CustomerID, AccountType, Balance, OpenedDate, Status)
                               OUTPUT INSERTED.AccountID
                               VALUES (@CustId, @Type, @Balance, @OpenedDate, @Status)";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@CustId", account.CustomerID);
                cmd.Parameters.AddWithValue("@Type", account.AccountType);
                cmd.Parameters.AddWithValue("@Balance", account.Balance);
                cmd.Parameters.AddWithValue("@OpenedDate", account.OpenedDate.ToDateTime(TimeOnly.MinValue));
                cmd.Parameters.AddWithValue("@Status", account.Status);

                account.AccountID = (int)cmd.ExecuteScalar();
                sqlTxn.Commit();
                return account;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public Account GetAccountById(int accountId) => GetAccountById(accountId, null);

        public Account GetAccountById(int accountId, SqlTransaction? sqlTxn)
        {
            string sql = "SELECT * FROM Account WHERE AccountID = @Id";
            SqlConnection activeConn = sqlTxn?.Connection ?? conn;
            using SqlCommand cmd = new SqlCommand(sql, activeConn, sqlTxn);
            cmd.Parameters.AddWithValue("@Id", accountId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapAccount(reader);
            }
            throw new AccountNotFoundException($"Account #{accountId} not found.");
        }

        public List<Account> GetAccountsByCustomerId(int customerId)
        {
            List<Account> list = new List<Account>();
            string sql = "SELECT * FROM Account WHERE CustomerID = @CustId";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustId", customerId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapAccount(reader));
            }
            return list;
        }

        public bool UpdateAccount(Account account) => UpdateAccount(account, null);

        public bool UpdateAccount(Account account, SqlTransaction? sqlTxn)
        {
            string sql = "UPDATE Account SET Balance = @Balance, Status = @Status WHERE AccountID = @Id";
            SqlConnection activeConn = sqlTxn?.Connection ?? conn;
            using SqlCommand cmd = new SqlCommand(sql, activeConn, sqlTxn);
            cmd.Parameters.AddWithValue("@Balance", account.Balance);
            cmd.Parameters.AddWithValue("@Status", account.Status);
            cmd.Parameters.AddWithValue("@Id", account.AccountID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CloseAccount(int accountId)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string sql = "UPDATE Account SET Status = 'Closed' WHERE AccountID = @Id";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@Id", accountId);
                bool updated = cmd.ExecuteNonQuery() > 0;
                sqlTxn.Commit();
                return updated;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        private Account MapAccount(SqlDataReader reader)
        {
            int id = (int)reader["AccountID"];
            int custId = (int)reader["CustomerID"];
            string type = reader["AccountType"].ToString()!;
            decimal bal = (decimal)reader["Balance"];
            DateOnly opened = DateOnly.FromDateTime((DateTime)reader["OpenedDate"]);
            string status = reader["Status"].ToString()!;

            if (type == "Checking")
                return new CheckingAccount(id, custId, bal, opened, 5000m, status);
            else
                return new SavingsAccount(id, custId, bal, opened, 0.04m, status);
        }
    }
}