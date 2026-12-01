using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BankSphere.Entity
{
    public abstract class Account
    {
        public const decimal MinBalance = 0.00m;

        private int _accountId;
        private int _customerId;
        private string _accountType = string.Empty;
        private decimal _balance;
        private DateOnly _openedDate;
        private string _status = "Active";

        protected Account() { }

        protected Account(int accountId, int customerId, string accountType, decimal balance, DateOnly openedDate, string status = "Active")
        {
            if (balance < MinBalance)
                throw new ArgumentException("Balance cannot be negative.");

            _accountId = accountId;
            _customerId = customerId;
            _accountType = accountType;
            _balance = balance;
            _openedDate = openedDate;
            _status = status;
        }

        public int AccountID { get => _accountId; set => _accountId = value; }
        public int CustomerID { get => _customerId; set => _customerId = value; }
        public string AccountType { get => _accountType; set => _accountType = value; }
        public decimal Balance
        {
            get => _balance;
            set
            {
                if (value < MinBalance)
                    throw new ArgumentException("Balance cannot be negative.");
                _balance = value;
            }
        }
        public DateOnly OpenedDate { get => _openedDate; set => _openedDate = value; }
        public string Status { get => _status; set => _status = value; }

        // Helper for subclasses (like CheckingAccount overdraft)
        protected void AdjustBalance(decimal amount) => _balance += amount;

        public void Deposit(decimal amount)
        {
            ValidateActiveAndAmount(amount);
            checked { _balance += amount; }
        }

        public void Deposit(decimal amount, string note)
        {
            Deposit(amount);
            Console.WriteLine($"   [Deposit Note]: {note}");
        }

        public virtual void Withdraw(decimal amount)
        {
            ValidateActiveAndAmount(amount);
            if (_balance - amount < MinBalance)
                throw new InvalidOperationException("Insufficient balance.");

            _balance -= amount;
        }

        protected void ValidateActiveAndAmount(decimal amount)
        {
            if (_status != "Active")
                throw new InvalidOperationException($"Account #{_accountId} is {_status}. Transactions not allowed.");
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");
        }

        public override string ToString() =>
            $"Account #{_accountId} ({_accountType}) | CustID: {_customerId} | Balance: {_balance.ToString("C", new CultureInfo("en-IN"))} | Status: {_status}";
    }
}
