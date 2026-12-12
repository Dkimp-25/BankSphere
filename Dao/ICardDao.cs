using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public interface ICardDao
    {
        Card IssueCard(Card card);
        List<Card> GetCardsByAccountId(int accountId);
        bool BlockCard(int cardId);
        bool Authorize(int cardId, decimal amount);
    }
}
