using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BankSphere.Entity
{
    public class Transaction
    {
        private int _transactionId;
        private int _accountId;
        private string _transactionType = "";
        private decimal _amount;
        private DateTime _transactionDate;
        private int? _relatedAccountId;

        public Transaction() { }

        public Transaction(int transactionId, int accountId, string type, decimal amount, DateTime date, int? relatedAccountId = null)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than 0.");
            }
            _transactionId = transactionId;
            _accountId = accountId;
            _transactionType = type;
            _amount = amount;
            _transactionDate = date;
            _relatedAccountId = relatedAccountId;
        }

        public int TransactionID { get { return _transactionId; } set { _transactionId = value; } }
        public int AccountID { get { return _accountId; } set { _accountId = value; } }
        public string TransactionType { get { return _transactionType; } set { _transactionType = value; } }
        public decimal Amount { get { return _amount; } set { _amount = value; } }
        public DateTime TransactionDate { get { return _transactionDate; } set { _transactionDate = value; } }
        public int? RelatedAccountID { get { return _relatedAccountId; } set { _relatedAccountId = value; } }

        public override string ToString()
        {
            return $"Txn #{_transactionId} | Acc #{_accountId} | {_transactionType}: Rs.{_amount}";
        }
    }

    public class TransferTransaction : Transaction
    {
        public TransferTransaction() { TransactionType = "Transfer"; }

        public TransferTransaction(int transactionId, int fromAccountId, int toAccountId, decimal amount, DateTime date)
            : base(transactionId, fromAccountId, "Transfer", amount, date, toAccountId)
        {
            if (fromAccountId == toAccountId)
            {
                throw new ArgumentException("Source and destination accounts cannot be same.");
            }
        }
    }
}