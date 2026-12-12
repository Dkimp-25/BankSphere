using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public interface IAccountDao
    {
        Account GetAccountById(int accountId);
        List<Account> GetAccountsByCustomerId(int customerId);
        Account OpenAccount(Account account);
        bool UpdateAccount(Account account);
        bool CloseAccount(int accountId);
    }
}
