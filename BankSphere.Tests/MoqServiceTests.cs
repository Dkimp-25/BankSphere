using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using Moq;
using NUnit.Framework;
using System;

namespace BankSphere.Tests
{
    [TestFixture]
    public class MoqServiceTests
    {
        private Mock<IAccount> _mockAccountService = null!;
        private Mock<IFraudDetection> _mockFraudService = null!;
        private TransactionServiceImpl _txnService = null!;
        private CardServiceImpl _cardService = null!;

        [SetUp]
        public void Setup()
        {
            _mockAccountService = new Mock<IAccount>();
            _mockFraudService = new Mock<IFraudDetection>();
            _txnService = new TransactionServiceImpl(_mockAccountService.Object, _mockFraudService.Object);
            _cardService = new CardServiceImpl(_mockAccountService.Object, _mockFraudService.Object);
        }

        [Test]
        public void MOQ01_Deposit_ValidAmount_UpdatesAccountAndEvaluatesFraud()
        {
            var acc = new SavingsAccount(1, 101, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active");
            _mockAccountService.Setup(s => s.GetAccountById(1)).Returns(acc);
            _mockAccountService.Setup(s => s.UpdateAccount(acc)).Returns(true);

            var txn = _txnService.Deposit(1, 2000m);

            Assert.That(acc.Balance, Is.EqualTo(7000m));
            Assert.That(txn.Amount, Is.EqualTo(2000m));
            _mockAccountService.Verify(s => s.UpdateAccount(acc), Times.Once);
            _mockFraudService.Verify(f => f.Evaluate(It.IsAny<Transaction>()), Times.Once);
        }

        [Test]
        public void MOQ02_Transfer_HighValue_TriggersMockFraudEvaluation()
        {
            var fromAcc = new CheckingAccount(1, 101, 100000m, DateOnly.FromDateTime(DateTime.Today), 5000m, "Active");
            var toAcc = new SavingsAccount(2, 102, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active");

            _mockAccountService.Setup(s => s.GetAccountById(1)).Returns(fromAcc);
            _mockAccountService.Setup(s => s.GetAccountById(2)).Returns(toAcc);

            var txn = _txnService.Transfer(1, 2, 60000m);

            Assert.That(fromAcc.Balance, Is.EqualTo(40000m));
            Assert.That(toAcc.Balance, Is.EqualTo(70000m));
            _mockAccountService.Verify(s => s.UpdateAccount(It.IsAny<Account>()), Times.Exactly(2));
            _mockFraudService.Verify(f => f.Evaluate(It.Is<Transaction>(t => t.Amount == 60000m)), Times.Once);
        }

        [Test]
        public void MOQ03_CardAuthorize_InsufficientFunds_NeverCallsUpdateOrFraud()
        {
            var acc = new SavingsAccount(1, 101, 500m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active");
            _mockAccountService.Setup(s => s.GetAccountById(1)).Returns(acc);

            var card = _cardService.IssueCard(new Card(0, 1, "XXXX-XXXX-XXXX-9999", DateOnly.FromDateTime(DateTime.Today.AddYears(2)), "Active"));

            Assert.Throws<InsufficientBalanceException>(() => _cardService.Authorize(card.CardID, 2000m));
            _mockAccountService.Verify(s => s.UpdateAccount(It.IsAny<Account>()), Times.Never);
            _mockFraudService.Verify(f => f.Evaluate(It.IsAny<Transaction>()), Times.Never);
        }

        [Test]
        public void MOQ04_BranchAndTransferEntity_PropertiesAndToString_WorkProperly()
        {
            var branch = new Branch(10, "Coimbatore Main", "Coimbatore");
            var transferTxn = new TransferTransaction(1, 101, 102, 1500m, DateTime.Now);

            Assert.That(branch.BranchName, Is.EqualTo("Coimbatore Main"));
            Assert.That(branch.ToString(), Does.Contain("Coimbatore"));
            Assert.That(transferTxn.RelatedAccountID, Is.EqualTo(102));
        }
    }
}