using NUnit.Framework;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using System;

namespace BankSphere.Tests
{
    [TestFixture]
    public class TransactionTests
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

        // TC02: Deposit and withdraw zero and negative amounts (Data-Driven Test)
        [TestCase(0)]
        [TestCase(-100)]
        [TestCase(-0.50)]
        public void TC02_DepositAndWithdraw_ZeroOrNegativeAmount_ThrowsInvalidAmount(decimal invalidAmount)
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));

            Assert.Throws<InvalidTransactionAmountException>(() => _txnService.Deposit(acc.AccountID, invalidAmount));
            Assert.Throws<InvalidTransactionAmountException>(() => _txnService.Withdraw(acc.AccountID, invalidAmount));
        }

        // TC05: Transfer money between two different accounts
        [Test]
        public void TC05_Transfer_BetweenTwoAccounts_UpdatesBothBalances()
        {
            Account src = _accountService.OpenAccount(new SavingsAccount(0, 1, 15000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            Account dest = _accountService.OpenAccount(new CheckingAccount(0, 2, 5000m, DateOnly.FromDateTime(DateTime.Today), 5000m));

            _txnService.Transfer(src.AccountID, dest.AccountID, 4000m);

            Assert.That(_accountService.GetAccountById(src.AccountID).Balance, Is.EqualTo(11000m));
            Assert.That(_accountService.GetAccountById(dest.AccountID).Balance, Is.EqualTo(9000m));
        }

        // TC06: Transfer where source and destination account are the same
        [Test]
        public void TC06_Transfer_SameSourceAndDestination_RejectedAndBalanceUnchanged()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));

            Assert.Throws<ArgumentException>(() => _txnService.Transfer(acc.AccountID, acc.AccountID, 2000m));
            Assert.That(_accountService.GetAccountById(acc.AccountID).Balance, Is.EqualTo(10000m));
        }

        // TC13: Get a statement for a date range, including a range with no transactions
        [Test]
        public void TC13_GetStatement_ValidRangeAndEmptyRange()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            _txnService.Deposit(acc.AccountID, 2000m);

            var validList = _txnService.GetStatement(acc.AccountID, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));
            Assert.That(validList.Count, Is.EqualTo(1));

            var emptyList = _txnService.GetStatement(acc.AccountID, DateTime.Now.AddYears(-5), DateTime.Now.AddYears(-4));
            Assert.That(emptyList, Is.Empty);
        }
    }
}