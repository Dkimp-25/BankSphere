using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BankSphere.Entity
{
    public abstract class Account
    {
        private int _accountId;
        private int _customerId;
        private string _accountType = "";
        private decimal _balance;
        private DateOnly _openedDate;
        private string _status = "Active";

        public Account() { }

        public Account(int accountId, int customerId, string accountType, decimal balance, DateOnly openedDate, string status = "Active")
        {
            if (balance < 0)
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
            _accountId = accountId;
            _customerId = customerId;
            _accountType = accountType;
            _balance = balance;
            _openedDate = openedDate;
            _status = status;
        }

        public int AccountID { get { return _accountId; } set { _accountId = value; } }
        public int CustomerID { get { return _customerId; } set { _customerId = value; } }
        public string AccountType { get { return _accountType; } set { _accountType = value; } }
        public decimal Balance { get { return _balance; } set { _balance = value; } }
        public DateOnly OpenedDate { get { return _openedDate; } set { _openedDate = value; } }
        public string Status { get { return _status; } set { _status = value; } }

        public void Deposit(decimal amount)
        {
            if (_status != "Active")
            {
                throw new InvalidOperationException("Account is not active.");
            }
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than 0.");
            }
            _balance = _balance + amount;
        }

        public virtual void Withdraw(decimal amount)
        {
            if (_status != "Active")
            {
                throw new InvalidOperationException("Account is not active.");
            }
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than 0.");
            }
            if (_balance < amount)
            {
                throw new InvalidOperationException("Insufficient balance.");
            }
            _balance = _balance - amount;
        }

        public override string ToString()
        {
            return $"Account #{_accountId} ({_accountType}) | Balance: Rs.{_balance} | Status: {_status}";
        }
    }
}