using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class CardServiceImpl : ICardService
    {
        private IAccountService _accountService;
        private List<Card> _cards = new List<Card>();
        private int _nextCardId = 1;

        public CardServiceImpl(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public Card IssueCard(Card card)
        {
            _accountService.GetAccountById(card.AccountID);
            card.CardID = _nextCardId++;
            _cards.Add(card);
            return card;
        }

        public List<Card> GetCardsByAccountId(int accountId)
        {
            List<Card> result = new List<Card>();
            foreach (var c in _cards)
            {
                if (c.AccountID == accountId) result.Add(c);
            }
            return result;
        }

        public bool BlockCard(int cardId)
        {
            foreach (var c in _cards)
            {
                if (c.CardID == cardId)
                {
                    c.Block();
                    return true;
                }
            }
            return false;
        }

        public bool Authorize(int cardId, decimal amount)
        {
            Card? target = null;
            foreach (var c in _cards)
            {
                if (c.CardID == cardId) { target = c; break; }
            }

            if (target == null) throw new Exception($"Card #{cardId} not found.");
            if (target.Status == "Blocked") throw new AccountFrozenException($"Card #{cardId} is Blocked.");
            if (target.IsExpired()) throw new CardExpiredException($"Card #{cardId} has expired.");

            Account acc = _accountService.GetAccountById(target.AccountID);
            if (acc.Status != "Active") throw new AccountFrozenException($"Linked Account #{acc.AccountID} is {acc.Status}.");
            if (acc.Balance < amount) throw new InsufficientBalanceException("Insufficient balance for card payment.");

            acc.Withdraw(amount);
            return true;
        }
    }
}
