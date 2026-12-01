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
            OverdraftLimit = overdraftLimit;
        }

        public decimal OverdraftLimit
        {
            get => _overdraftLimit;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Overdraft limit cannot be negative.");
                _overdraftLimit = value;
            }
        }

        public override void Withdraw(decimal amount)
        {
            ValidateActiveAndAmount(amount);
            if (Balance + _overdraftLimit < amount)
                throw new InvalidOperationException("Exceeds balance and overdraft limit.");

            AdjustBalance(-amount);
        }
    }
}
