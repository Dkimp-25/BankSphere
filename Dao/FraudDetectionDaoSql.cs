using BankSphere.Entity;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BankSphere.Dao
{
    public class FraudDetectionDaoSql : IFraudDetectionDao
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();

        public FraudFlag? Evaluate(Transaction transaction) => Evaluate(transaction, null);

        public FraudFlag? Evaluate(Transaction transaction, SqlTransaction? sqlTxn)
        {
            SqlConnection activeConn = sqlTxn?.Connection ?? conn;

            string dupCheck = "SELECT COUNT(*) FROM FraudFlag WHERE TransactionID = @TxnId";
            using (SqlCommand dupCmd = new SqlCommand(dupCheck, activeConn, sqlTxn))
            {
                dupCmd.Parameters.AddWithValue("@TxnId", transaction.TransactionID);
                if ((int)dupCmd.ExecuteScalar() > 0)
                    throw new Exception($"Transaction #{transaction.TransactionID} is already flagged.");
            }

            string? reason = null;

            // Rule 1: High value > Rs.50,000
            if (transaction.Amount > 50000m)
            {
                reason = "High value transaction (> Rs.50,000)";
            }
            else if (transaction.TransactionType == "Transfer")
            {
                // Rule 2: 3+ transfers within 10 minutes
                string countSql = @"SELECT COUNT(*) FROM [Transaction]
                                    WHERE AccountID = @AccId AND TransactionType = 'Transfer'
                                    AND TransactionDate >= DATEADD(MINUTE, -10, GETDATE())";
                using SqlCommand countCmd = new SqlCommand(countSql, activeConn, sqlTxn);
                countCmd.Parameters.AddWithValue("@AccId", transaction.AccountID);
                int recentTransfers = (int)countCmd.ExecuteScalar();
                if (recentTransfers >= 3)
                    reason = "3+ rapid transfers within 10 minutes";
            }

            if (reason != null)
            {
                DateTime flaggedOn = DateTime.Now;
                string insertSql = @"INSERT INTO FraudFlag (TransactionID, Reason, FlaggedOn, Reviewed)
                                     OUTPUT INSERTED.FlagID
                                     VALUES (@TxnId, @Reason, @FlaggedOn, 0)";
                using SqlCommand cmd = new SqlCommand(insertSql, activeConn, sqlTxn);
                cmd.Parameters.AddWithValue("@TxnId", transaction.TransactionID);
                cmd.Parameters.AddWithValue("@Reason", reason);
                cmd.Parameters.AddWithValue("@FlaggedOn", flaggedOn);
                int flagId = (int)cmd.ExecuteScalar();

                return new FraudFlag(flagId, transaction.TransactionID, reason, flaggedOn, false);
            }
            return null;
        }

        public List<FraudFlag> GetReviewedFlags()
        {
            List<FraudFlag> flags = new List<FraudFlag>();
            string sql = "SELECT * FROM FraudFlag WHERE Reviewed = 1";
            using SqlCommand cmd = new SqlCommand(sql, conn);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                flags.Add(new FraudFlag(
                    (int)reader["FlagID"],
                    (int)reader["TransactionID"],
                    reader["Reason"].ToString()!,
                    (DateTime)reader["FlaggedOn"],
                    (bool)reader["Reviewed"]
                ));
            }
            return flags;
        }

        public List<FraudFlag> GetUnreviewedFlags()
        {
            List<FraudFlag> flags = new List<FraudFlag>();
            string sql = "SELECT * FROM FraudFlag WHERE Reviewed = 0";
            using SqlCommand cmd = new SqlCommand(sql, conn);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                flags.Add(new FraudFlag(
                    (int)reader["FlagID"],
                    (int)reader["TransactionID"],
                    reader["Reason"].ToString()!,
                    (DateTime)reader["FlaggedOn"],
                    (bool)reader["Reviewed"]
                ));
            }
            return flags;
        }

        public bool ReviewFlag(int flagId)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string sql = "UPDATE FraudFlag SET Reviewed = 1 WHERE FlagID = @Id AND Reviewed = 0";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@Id", flagId);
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
    }
}