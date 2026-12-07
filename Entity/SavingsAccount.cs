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
            if (interestRate < 0 || interestRate > 1)
            {
                throw new ArgumentException("Interest rate must be between 0 and 1.");
            }
            _interestRate = interestRate;
        }

        public decimal InterestRate { get { return _interestRate; } set { _interestRate = value; } }

        public decimal ApplyMonthlyInterest()
        {
            if (Status != "Active")
            {
                throw new InvalidOperationException("Account is not active.");
            }
            decimal interest = Math.Round(Balance * (_interestRate / 12), 2);
            Balance = Balance + interest;
            return interest;
        }
    }
}