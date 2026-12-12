using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Services
{
    public class AccountServiceImpl : IAccountDao
    {
        private readonly IAccountDao? _accountDao;
        private List<Account> _accounts = new List<Account>();
        private int _nextId = 1;

        public AccountServiceImpl() { }

        public AccountServiceImpl(IAccountDao accountDao)
        {
            _accountDao = accountDao;
        }

        public Account OpenAccount(Account account)
        {
            if (_accountDao != null) return _accountDao.OpenAccount(account);

            account.AccountID = _nextId++;
            _accounts.Add(account);
            return account;
        }

        public Account GetAccountById(int accountId)
        {
            if (_accountDao != null) return _accountDao.GetAccountById(accountId);

            foreach (var acc in _accounts)
            {
                if (acc.AccountID == accountId) return acc;
            }
            throw new AccountNotFoundException($"Account #{accountId} not found.");
        }

        public List<Account> GetAccountsByCustomerId(int customerId)
        {
            if (_accountDao != null) return _accountDao.GetAccountsByCustomerId(customerId);

            List<Account> result = new List<Account>();
            foreach (var acc in _accounts)
            {
                if (acc.CustomerID == customerId) result.Add(acc);
            }
            return result;
        }

        public bool UpdateAccount(Account account)
        {
            if (_accountDao != null) return _accountDao.UpdateAccount(account);

            Account existing = GetAccountById(account.AccountID);
            existing.Balance = account.Balance;
            existing.Status = account.Status;
            return true;
        }

        public bool CloseAccount(int accountId)
        {
            if (_accountDao != null) return _accountDao.CloseAccount(accountId);

            Account existing = GetAccountById(accountId);
            existing.Status = "Closed";
            return true;
        }
    }
}
