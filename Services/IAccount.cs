using BankSphere.Entity;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public interface IAccount
    {
        Account OpenAccount(Account account);
        Account GetAccountById(int accountId);
        List<Account> GetAccountsByCustomerId(int customerId);
        bool UpdateAccount(Account account);
        bool CloseAccount(int accountId);
    }
}