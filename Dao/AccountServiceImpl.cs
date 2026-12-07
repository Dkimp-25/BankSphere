using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class AccountServiceImpl : IAccountService
    {
        private List<Account> _accounts = new List<Account>();
        private int _nextId = 1;

        public Account OpenAccount(Account account)
        {
            account.AccountID = _nextId++;
            _accounts.Add(account);
            return account;
        }

        public Account GetAccountById(int accountId)
        {
            foreach (var acc in _accounts)
            {
                if (acc.AccountID == accountId) return acc;
            }
            throw new AccountNotFoundException($"Account #{accountId} not found.");
        }

        public List<Account> GetAccountsByCustomerId(int customerId)
        {
            List<Account> result = new List<Account>();
            foreach (var acc in _accounts)
            {
                if (acc.CustomerID == customerId) result.Add(acc);
            }
            return result;
        }

        public bool UpdateAccount(Account account)
        {
            Account existing = GetAccountById(account.AccountID);
            existing.Status = account.Status;
            return true;
        }

        public bool CloseAccount(int accountId)
        {
            Account existing = GetAccountById(accountId);
            existing.Status = "Closed";
            return true;
        }
    }
}
