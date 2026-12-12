using NUnit.Framework;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using System;
using System.Collections.Generic;

namespace BankSphere.Tests
{
    [TestFixture]
    public class CardTests
    {
        private AccountServiceImpl _accountService = null!;
        private CardServiceImpl _cardService = null!;

        [SetUp]
        public void Setup()
        {
            _accountService = new AccountServiceImpl();
            _cardService = new CardServiceImpl(_accountService);
        }

        // TC08: Authorize a payment with an expired card and with a blocked card
        [Test]
        public void TC08_CardAuthorize_ExpiredAndBlockedCard_Rejected()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 20000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));

            Card expiredCard = _cardService.IssueCard(new Card(0, acc.AccountID, "**** **** **** 1111", DateOnly.FromDateTime(DateTime.Today.AddDays(-5))));
            Assert.Throws<CardExpiredException>(() => _cardService.Authorize(expiredCard.CardID, 500m));

            Card blockedCard = _cardService.IssueCard(new Card(0, acc.AccountID, "**** **** **** 2222", DateOnly.FromDateTime(DateTime.Today.AddYears(2))));
            _cardService.BlockCard(blockedCard.CardID);
            Assert.Throws<AccountFrozenException>(() => _cardService.Authorize(blockedCard.CardID, 500m));
        }

        // TC16: Valid Card Authorization deducts balance cleanly
        [Test]
        public void TC16_CardAuthorize_ValidActiveCard_DeductsAccountBalance()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            Card card = _cardService.IssueCard(new Card(0, acc.AccountID, "**** **** **** 4321", DateOnly.FromDateTime(DateTime.Today.AddYears(2))));

            bool authorized = _cardService.Authorize(card.CardID, 2500m);

            Assert.That(authorized, Is.True);
            Assert.That(_accountService.GetAccountById(acc.AccountID).Balance, Is.EqualTo(7500m));
        }

        // TC20: Get Cards By Account ID returns linked cards
        [Test]
        public void TC20_GetCardsByAccountId_ReturnsLinkedCards()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 15000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            _cardService.IssueCard(new Card(0, acc.AccountID, "**** **** **** 5555", DateOnly.FromDateTime(DateTime.Today.AddYears(3))));
            _cardService.IssueCard(new Card(0, acc.AccountID, "**** **** **** 6666", DateOnly.FromDateTime(DateTime.Today.AddYears(3))));

            List<Card> cards = _cardService.GetCardsByAccountId(acc.AccountID);

            Assert.That(cards.Count, Is.EqualTo(2));
        }
    }
}