using BankSphere.Entity;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public interface ICard
    {
        Card IssueCard(Card card);
        List<Card> GetCardsByAccountId(int accountId);
        bool BlockCard(int cardId);
        bool Authorize(int cardId, decimal amount);
    }
}