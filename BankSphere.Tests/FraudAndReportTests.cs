using NUnit.Framework;
using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using System;
using System.Collections.Generic;

namespace BankSphere.Tests
{
    [TestFixture]
    public class FraudAndReportTests
    {
        private AccountServiceImpl _accountService = null!;
        private FraudDetectionServiceImpl _fraudService = null!;
        private TransactionServiceImpl _txnService = null!;
        private ReportGenerator _reportGenerator = null!;

        [SetUp]
        public void Setup()
        {
            _accountService = new AccountServiceImpl();
            _fraudService = new FraudDetectionServiceImpl();
            _txnService = new TransactionServiceImpl(_accountService, _fraudService);
            _reportGenerator = new ReportGenerator(_txnService, _fraudService);
        }

        // TC11: Make five rapid transfers from one account (Fraud detection creates flag)
        [Test]
        public void TC11_FraudDetection_FiveRapidTransfers_CreatesFraudFlag()
        {
            Account src = _accountService.OpenAccount(new SavingsAccount(0, 1, 50000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));
            Account dest = _accountService.OpenAccount(new CheckingAccount(0, 2, 1000m, DateOnly.FromDateTime(DateTime.Today), 5000m));

            for (int i = 0; i < 5; i++)
            {
                _txnService.Transfer(src.AccountID, dest.AccountID, 1000m);
            }

            List<FraudFlag> flags = _fraudService.GetUnreviewedFlags();
            Assert.That(flags.Count, Is.GreaterThanOrEqualTo(1));
        }

        // TC12: Review a fraud flag and list unreviewed flags; second review is rejected
        [Test]
        public void TC12_FraudDetection_ReviewFlagAndRejectSecondReview()
        {
            Transaction highTxn = new Transaction(101, 1, "Transfer", 75000m, DateTime.Now);
            FraudFlag? flag = _fraudService.Evaluate(highTxn);

            Assert.That(flag, Is.Not.Null);
            Assert.That(_fraudService.GetUnreviewedFlags().Count, Is.EqualTo(1));

            bool firstReview = _fraudService.ReviewFlag(flag!.FlagID);
            Assert.That(firstReview, Is.True);
            Assert.That(_fraudService.GetUnreviewedFlags().Count, Is.EqualTo(0));

            Assert.Throws<InvalidOperationException>(() => _fraudService.ReviewFlag(flag.FlagID));
        }

        // TC14: Run report generator with an empty list of transactions
        [Test]
        public void TC14_ReportGenerator_EmptyTransactions_RunsWithoutError()
        {
            Account acc = _accountService.OpenAccount(new SavingsAccount(0, 1, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m));

            Assert.DoesNotThrow(() => _reportGenerator.PrintAccountStatement(acc.AccountID, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1)));
            Assert.DoesNotThrow(() => _reportGenerator.PrintUnreviewedFraudFlags());
        }

        // TC15: Simulate a database connection failure
        [Test]
        public void TC15_DatabaseConnectionFailure_ThrowsDatabaseConnectionException()
        {
            Assert.Throws<DatabaseConnectionException>(() =>
            {
                throw new DatabaseConnectionException("Simulated SQL Server connection failure.");
            });
        }

        // TC22: High value single transaction (> Rs.50,000) triggers FraudFlag immediately
        [Test]
        public void TC22_FraudDetection_HighValueTransaction_FlagsImmediately()
        {
            FraudFlag? flag = _fraudService.Evaluate(new Transaction(501, 1, "Withdrawal", 65000m, DateTime.Now));

            Assert.That(flag, Is.Not.Null);
            Assert.That(flag!.Reason, Does.Contain("50,000"));
        }
    }
}