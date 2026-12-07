using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public interface ICustomerService
    {
        Customer GetCustomerById(int customerId);
        Customer GetCustomerByNationalId(string nationalId);
        Customer RegisterCustomer(Customer customer);
        bool UpdateCustomer(Customer customer);
        bool DeleteCustomer(int customerId);
    }

    public interface IAccountService
    {
        Account GetAccountById(int accountId);
        List<Account> GetAccountsByCustomerId(int customerId);
        Account OpenAccount(Account account);
        bool UpdateAccount(Account account);
        bool CloseAccount(int accountId);
    }

    public interface ITransactionService
    {
        Transaction Deposit(int accountId, decimal amount);
        Transaction Withdraw(int accountId, decimal amount);
        Transaction Transfer(int fromAccountId, int toAccountId, decimal amount);
        List<Transaction> GetStatement(int accountId, DateTime from, DateTime to);
    }

    public interface ICardService
    {
        List<Card> GetCardsByAccountId(int accountId);
        Card IssueCard(Card card);
        bool BlockCard(int cardId);
        bool Authorize(int cardId, decimal amount);
    }

    public interface IFraudDetectionService
    {
        FraudFlag? Evaluate(Transaction transaction);
        List<FraudFlag> GetUnreviewedFlags();
        bool ReviewFlag(int flagId);
    }
}
