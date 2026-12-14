using BankSphere.Entity;
using System;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public interface ITransaction
    {
        Transaction Deposit(int accountId, decimal amount);
        Transaction Withdraw(int accountId, decimal amount);
        Transaction Transfer(int fromAccountId, int toAccountId, decimal amount);
        List<Transaction> GetStatement(int accountId, DateTime fromDate, DateTime toDate);
        List<Transaction> GetAllTransactions();
    }
}