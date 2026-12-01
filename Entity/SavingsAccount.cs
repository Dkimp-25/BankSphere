using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class SavingsAccount : Account
    {
        private decimal _interestRate;

        public SavingsAccount() { AccountType = "Savings"; }

        public SavingsAccount(int accountId, int customerId, decimal balance, DateOnly openedDate, decimal interestRate, string status = "Active")
            : base(accountId, customerId, "Savings", balance, openedDate, status)
        {
            InterestRate = interestRate;
        }

        public decimal InterestRate
        {
            get => _interestRate;
            set
            {
                if (value < 0 || value > 1)
                    throw new ArgumentException("Interest rate must be between 0 and 1.");
                _interestRate = value;
            }
        }

        public decimal ApplyMonthlyInterest()
        {
            if (Status != "Active")
                throw new InvalidOperationException("Cannot apply interest to non-active account.");

            decimal interest = Math.Round(Balance * (_interestRate / 12), 2);
            Balance += interest;
            return interest;
        }
    }
}
