using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;
using System;

namespace BankSphere.Tests
{
    [TestFixture]
    public class SqlDaoIntegrationTests
    {
        private CustomerDaoSql _custDao = null!;
        private AccountDaoSql _accDao = null!;
        private FraudDetectionDaoSql _fraudDao = null!;
        private TransactionDaoSql _txnDao = null!;
        private CardDaoSql _cardDao = null!;

        [SetUp]
        public void Setup()
        {
            CleanTestDatabase();
            _custDao = new CustomerDaoSql();
            _accDao = new AccountDaoSql();
            _fraudDao = new FraudDetectionDaoSql();
            _txnDao = new TransactionDaoSql(_accDao, _fraudDao);
            _cardDao = new CardDaoSql(_accDao, _fraudDao);
        }

        [TearDown]
        public void Cleanup()
        {
             CleanTestDatabase(); // Commented out so test data stays in BankSphereTestDB for SSMS verification
        }

        private void CleanTestDatabase()
        {
            using SqlConnection conn = DBConnection.GetConnection();
            using SqlCommand cmd = new SqlCommand(@"
                DELETE FROM FraudFlag;
                DELETE FROM Card;
                DELETE FROM [Transaction];
                DELETE FROM Account;
                DELETE FROM Customer;", conn);
            cmd.ExecuteNonQuery();
        }

        [Test]
        public void SQL01_CustomerAndAccountDao_FullLifecycle_StoresInTestDB()
        {
            var cust = _custDao.RegisterCustomer(new Customer(0, "Test", "User", "test@banksphere.com", "NID999001"));
            Assert.That(cust.CustomerID, Is.GreaterThan(0));

            var fetched = _custDao.GetCustomerByNationalId("NID999001");
            Assert.That(fetched.FirstName, Is.EqualTo("Test"));

            var acc = _accDao.OpenAccount(new SavingsAccount(0, cust.CustomerID, 15000m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active"));
            Assert.That(acc.AccountID, Is.GreaterThan(0));

            var accounts = _accDao.GetAccountsByCustomerId(cust.CustomerID);
            Assert.That(accounts.Count, Is.EqualTo(1));
        }

        [Test]
        public void SQL02_TransactionAndFraudDao_TransferAndHighValueFlag_StoresInTestDB()
        {
            var c1 = _custDao.RegisterCustomer(new Customer(0, "Sender", "One", "s1@test.com", "NID999002"));
            var c2 = _custDao.RegisterCustomer(new Customer(0, "Receiver", "Two", "r2@test.com", "NID999003"));

            var acc1 = _accDao.OpenAccount(new CheckingAccount(0, c1.CustomerID, 80000m, DateOnly.FromDateTime(DateTime.Today), 5000m, "Active"));
            var acc2 = _accDao.OpenAccount(new SavingsAccount(0, c2.CustomerID, 5000m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active"));

            var txn = _txnDao.Transfer(acc1.AccountID, acc2.AccountID, 60000m);
            Assert.That(txn.TransactionID, Is.GreaterThan(0));

            var flags = _fraudDao.GetUnreviewedFlags();
            Assert.That(flags.Count, Is.EqualTo(1));

            bool reviewed = _fraudDao.ReviewFlag(flags[0].FlagID);
            Assert.That(reviewed, Is.True);
            Assert.That(_fraudDao.GetReviewedFlags().Count, Is.EqualTo(1));
        }

        [Test]
        public void SQL03_CardDao_IssueAuthorizeAndBlock_StoresInTestDB()
        {
            var cust = _custDao.RegisterCustomer(new Customer(0, "Card", "Holder", "card@test.com", "NID999004"));
            var acc = _accDao.OpenAccount(new SavingsAccount(0, cust.CustomerID, 10000m, DateOnly.FromDateTime(DateTime.Today), 0.04m, "Active"));

            var card = _cardDao.IssueCard(new Card(0, acc.AccountID, "XXXX-XXXX-XXXX-4321", DateOnly.FromDateTime(DateTime.Today.AddYears(3)), "Active"));
            bool authorized = _cardDao.Authorize(card.CardID, 2500m);
            Assert.That(authorized, Is.True);

            Assert.That(_cardDao.BlockCard(card.CardID), Is.True);
            Assert.Throws<AccountFrozenException>(() => _cardDao.Authorize(card.CardID, 500m));
        }
    }
}