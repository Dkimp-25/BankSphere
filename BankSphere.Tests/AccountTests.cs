using NUnit.Framework;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using System;
using System.Collections.Generic;

namespace BankSphere.Tests
{
    [TestFixture]
    public class AccountTests
    {
        private AccountServiceImpl _accountService = null!;
        private FraudDetectionServiceImpl _fraudService = null!;
        private TransactionServiceImpl _txnService = null!;

        [SetUp]
        public void Setup()
        {
            _accountService = new AccountServiceImpl();
            _fraudService = new FraudDetectionServiceImpl();
            _txnService = new TransactionServiceImpl(_accountService, _fraudService);
        }

        // TC01: Withdraw more than available balance from a Savings account
        [Test]
        public void TC01_SavingsWithdraw_MoreThanBalance_ThrowsExceptionAndBalanceUnchanged()
        {
            SavingsAccount sav = new SavingsAccount(1, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m);

            Assert.Throws<InvalidOperationException>(() => sav.Withdraw(7000m));
            Assert.That(sav.Balance, Is.EqualTo(5000m));

            Account dbSav = _accountService.OpenAccount(new SavingsAccount(0, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            Assert.Throws<InsufficientBalanceException>(() => _txnService.Withdraw(dbSav.AccountID, 7000m));
        }

        // TC03: Withdraw from Checking account using overdraft, within and beyond overdraft limit
        [Test]
        public void TC03_CheckingWithdraw_WithinAndBeyondOverdraftLimit()
        {
            CheckingAccount chk = new CheckingAccount(1, 1, 2000m, DateOnly.FromDateTime(DateTime.Today), 5000m);

            chk.Withdraw(6000m);
            Assert.That(chk.Balance, Is.EqualTo(-4000m));

            Assert.Throws<InvalidOperationException>(() => chk.Withdraw(2000m));
        }

        // TC07: Attempt a transaction on a Frozen or Closed account
        [Test]
        public void TC07_Transaction_OnFrozenOrClosedAccount_ThrowsAccountFrozen()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            acc.Status = "Frozen";
            _accountService.UpdateAccount(acc);

            Assert.Throws<AccountFrozenException>(() => _txnService.Deposit(acc.AccountID, 1000m));

            _accountService.CloseAccount(acc.AccountID);
            Assert.Throws<AccountFrozenException>(() => _txnService.Withdraw(acc.AccountID, 500m));
        }

        // TC09: Get an account whose ID does not exist
        [Test]
        public void TC09_GetAccountById_NonExistentId_ThrowsAccountNotFound()
        {
            Assert.Throws<AccountNotFoundException>(() => _accountService.GetAccountById(9999));
        }

        // TC10: Apply monthly interest, and set an interest rate outside 0 to 1
        [Test]
        public void TC10_SavingsAccount_ApplyInterestAndInvalidRate()
        {
            SavingsAccount sav = new SavingsAccount(1, 1, 12000m, DateOnly.FromDateTime(DateTime.Today), 0.06m);
            decimal interest = sav.ApplyMonthlyInterest();

            Assert.That(interest, Is.EqualTo(60m));
            Assert.That(sav.Balance, Is.EqualTo(12060m));
            Assert.Throws<ArgumentException>(() =>
                new SavingsAccount(2, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), 1.5m));
            Assert.Throws<ArgumentException>(() =>
                new SavingsAccount(3, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), -0.1m));
        }

        // TC19: Get Accounts By Customer ID returns all accounts belonging to customer
        [Test]
        public void TC19_GetAccountsByCustomerId_MultipleAccounts_ReturnsAll()
        {
            _accountService.OpenAccount(new SavingsAccount(0, 5, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            _accountService.OpenAccount(new CheckingAccount(0, 5, 5000m, DateOnly.FromDateTime(DateTime.Today), 5000m));

            List<Account> accounts = _accountService.GetAccountsByCustomerId(5);

            Assert.That(accounts.Count, Is.EqualTo(2));
        }
    }
}