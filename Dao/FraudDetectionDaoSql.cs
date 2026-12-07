using BankSphere.Entity;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class FraudDetectionDaoSql : IFraudDetectionService
    {
        public FraudFlag? Evaluate(Transaction transaction)
        {
            using SqlConnection conn = DBConnection.GetConnection();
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
                using SqlCommand countCmd = new SqlCommand(countSql, conn);
                countCmd.Parameters.AddWithValue("@AccId", transaction.AccountID);
                int recentTransfers = (int)countCmd.ExecuteScalar();
                if (recentTransfers >= 3)
                    reason = "3+ rapid transfers within 10 minutes";
            }

            if (reason != null)
            {
                string insertSql = @"INSERT INTO FraudFlag (TransactionID, Reason, FlaggedOn, Reviewed)
                                     OUTPUT INSERTED.FlagID
                                     VALUES (@TxnId, @Reason, @FlaggedOn, 0)";
                using SqlCommand cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@TxnId", transaction.TransactionID);
                cmd.Parameters.AddWithValue("@Reason", reason);
                cmd.Parameters.AddWithValue("@FlaggedOn", DateTime.Now);
                int flagId = (int)cmd.ExecuteScalar();

                return new FraudFlag(flagId, transaction.TransactionID, reason, DateTime.Now, false);
            }
            return null;
        }

        public List<FraudFlag> GetUnreviewedFlags()
        {
            List<FraudFlag> flags = new List<FraudFlag>();
            using SqlConnection conn = DBConnection.GetConnection();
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
            using SqlConnection conn = DBConnection.GetConnection();
            string sql = "UPDATE FraudFlag SET Reviewed = 1 WHERE FlagID = @Id AND Reviewed = 0";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", flagId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
