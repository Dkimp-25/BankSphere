using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class CheckingAccount : Account
    {
        private decimal _overdraftLimit;

        public CheckingAccount() { AccountType = "Checking"; }

        public CheckingAccount(int accountId, int customerId, decimal balance, DateOnly openedDate, decimal overdraftLimit, string status = "Active")
            : base(accountId, customerId, "Checking", balance, openedDate, status)
        {
            if (overdraftLimit < 0)
            {
                throw new ArgumentException("Overdraft limit cannot be negative.");
            }
            _overdraftLimit = overdraftLimit;
        }

        public decimal OverdraftLimit { get { return _overdraftLimit; } set { _overdraftLimit = value; } }

        public override void Withdraw(decimal amount)
        {
            if (Status != "Active")
            {
                throw new InvalidOperationException("Account is not active.");
            }
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than 0.");
            }
            if (Balance + _overdraftLimit < amount)
            {
                throw new InvalidOperationException("Exceeds balance and overdraft limit.");
            }
            Balance = Balance - amount;
        }
    }
}