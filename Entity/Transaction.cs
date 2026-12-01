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
        private string _transactionType = string.Empty;
        private decimal _amount;
        private DateTime _transactionDate;
        private int? _relatedAccountId;

        public Transaction() { }

        public Transaction(int transactionId, int accountId, string type, decimal amount, DateTime date, int? relatedAccountId = null)
        {
            Amount = amount;
            _transactionId = transactionId;
            _accountId = accountId;
            _transactionType = type;
            _transactionDate = date;
            _relatedAccountId = relatedAccountId;
        }

        public int TransactionID { get => _transactionId; set => _transactionId = value; }
        public int AccountID { get => _accountId; set => _accountId = value; }
        public string TransactionType { get => _transactionType; set => _transactionType = value; }
        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Transaction amount must be > 0.");
                _amount = value;
            }
        }
        public DateTime TransactionDate { get => _transactionDate; set => _transactionDate = value; }
        public int? RelatedAccountID { get => _relatedAccountId; set => _relatedAccountId = value; }

        public override string ToString()
        {
            string target = _relatedAccountId.HasValue ? $" -> To Acc #{_relatedAccountId.Value}" : "";
            return $"Txn #{_transactionId} | Acc #{_accountId} | {_transactionType}: {_amount.ToString("C", new CultureInfo("en-IN"))}{target} | {_transactionDate:yyyy-MM-dd HH:mm}";
        }
    }

    public class TransferTransaction : Transaction
    {
        public TransferTransaction() { TransactionType = "Transfer"; }

        public TransferTransaction(int transactionId, int fromAccountId, int toAccountId, decimal amount, DateTime date)
            : base(transactionId, fromAccountId, "Transfer", amount, date, toAccountId)
        {
            if (fromAccountId == toAccountId)
                throw new ArgumentException("Source and destination accounts cannot be the same.");
        }
    }
}
