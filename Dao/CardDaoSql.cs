using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class CardDaoSql : ICardDao
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();
        private IAccountDao _accountDao;
        private IFraudDetectionDao _fraudDao;

        public CardDaoSql(IAccountDao accountDao, IFraudDetectionDao fraudDao)
        {
            _accountDao = accountDao;
            _fraudDao = fraudDao;
        }

        public Card IssueCard(Card card)
        {
            _accountDao.GetAccountById(card.AccountID);
            string sql = @"INSERT INTO Card (AccountID, CardNumberMasked, ExpiryDate, Status)
                           OUTPUT INSERTED.CardID
                           VALUES (@AccId, @Masked, @Expiry, @Status)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AccId", card.AccountID);
            cmd.Parameters.AddWithValue("@Masked", card.CardNumberMasked);
            cmd.Parameters.AddWithValue("@Expiry", card.ExpiryDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@Status", card.Status);

            card.CardID = (int)cmd.ExecuteScalar();
            return card;
        }

        public List<Card> GetCardsByAccountId(int accountId)
        {
            List<Card> cards = new List<Card>();
            string sql = "SELECT * FROM Card WHERE AccountID = @AccId";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AccId", accountId);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cards.Add(new Card(
                    (int)reader["CardID"],
                    (int)reader["AccountID"],
                    reader["CardNumberMasked"].ToString()!,
                    DateOnly.FromDateTime((DateTime)reader["ExpiryDate"]),
                    reader["Status"].ToString()!
                ));
            }
            return cards;
        }

        public bool BlockCard(int cardId)
        {
            string sql = "UPDATE Card SET Status = 'Blocked' WHERE CardID = @Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", cardId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Authorize(int cardId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Card payment amount must be > 0.");
            string sql = "SELECT * FROM Card WHERE CardID = @Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", cardId);

            Card? target = null;
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    target = new Card(
                        (int)reader["CardID"],
                        (int)reader["AccountID"],
                        reader["CardNumberMasked"].ToString()!,
                        DateOnly.FromDateTime((DateTime)reader["ExpiryDate"]),
                        reader["Status"].ToString()!
                    );
                }
            }

            if (target == null) throw new Exception($"Card #{cardId} not found.");
            if (target.Status == "Blocked") throw new AccountFrozenException($"Card #{cardId} is Blocked.");
            if (target.IsExpired()) throw new CardExpiredException($"Card #{cardId} has expired.");

            Account acc = _accountDao.GetAccountById(target.AccountID);
            if (acc.Status != "Active") throw new AccountFrozenException($"Account #{acc.AccountID} is {acc.Status}.");
            if (acc.Balance < amount) throw new InsufficientBalanceException("Insufficient balance for card payment.");

            // 1. Deduct from Account & update DB
            acc.Withdraw(amount);
            _accountDao.UpdateAccount(acc);

            DateTime now = DateTime.Now;
            // 2. Record this Card Payment in [Transaction] table & get TransactionID
            string txnSql = @"INSERT INTO [Transaction] (AccountID, TransactionType, Amount, TransactionDate, RelatedAccountID)
                              OUTPUT INSERTED.TransactionID
                              VALUES (@AccId, @Type, @Amount, @Date, NULL)";
            using SqlCommand txnCmd = new SqlCommand(txnSql, conn);
            txnCmd.Parameters.AddWithValue("@AccId", acc.AccountID);
            txnCmd.Parameters.AddWithValue("@Type", "Withdrawal");
            txnCmd.Parameters.AddWithValue("@Amount", amount);
            txnCmd.Parameters.AddWithValue("@Date", now);
            int txnId = (int)txnCmd.ExecuteScalar();

            // 3. Evaluate Fraud Rules on this Card Transaction
            Transaction txn = new Transaction(txnId, acc.AccountID, "Withdrawal", amount, now);
            _fraudDao.Evaluate(txn);

            return true;
        }
    }
}