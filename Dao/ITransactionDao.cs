using BankSphere.Entity;
using System;
using System.Collections.Generic;

namespace BankSphere.Dao
{
    public interface ITransactionDao
    {
        Transaction Deposit(int accountId, decimal amount);
        Transaction Withdraw(int accountId, decimal amount);
        Transaction Transfer(int fromAccountId, int toAccountId, decimal amount);
        List<Transaction> GetStatement(int accountId, DateTime fromDate, DateTime toDate);
    }
}