using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class CardDaoSql : ICardService
    {
        private IAccountService _accountDao;

        public CardDaoSql(IAccountService accountDao)
        {
            _accountDao = accountDao;
        }

        public Card IssueCard(Card card)
        {
            _accountDao.GetAccountById(card.AccountID);
            using SqlConnection conn = DBConnection.GetConnection();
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
            using SqlConnection conn = DBConnection.GetConnection();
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
            using SqlConnection conn = DBConnection.GetConnection();
            string sql = "UPDATE Card SET Status = 'Blocked' WHERE CardID = @Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", cardId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Authorize(int cardId, decimal amount)
        {
            using SqlConnection conn = DBConnection.GetConnection();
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

            acc.Withdraw(amount);
            _accountDao.UpdateAccount(acc);
            return true;
        }
    }
}
