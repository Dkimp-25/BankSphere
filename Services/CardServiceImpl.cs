using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public class CardServiceImpl : ICard
    {
        private readonly IAccount _accountService;
        private readonly IFraudDetection _fraudService;
        private readonly List<Card> _cards = new List<Card>();
        private int _nextCardId = 1;

        public CardServiceImpl(IAccount accountService)
            : this(accountService, new FraudDetectionServiceImpl())
        {
        }

        public CardServiceImpl(IAccount accountService, IFraudDetection fraudService)
        {
            _accountService = accountService;
            _fraudService = fraudService;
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
            if (amount <= 0) throw new InvalidTransactionAmountException("Card payment amount must be > 0.");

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
            _accountService.UpdateAccount(acc);
            return true;
        }
    }
}