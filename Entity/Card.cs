using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class Card
    {
        private int _cardId;
        private int _accountId;
        private string _cardNumberMasked = "";
        private DateOnly _expiryDate;
        private string _status = "Active";

        public Card() { }

        public Card(int cardId, int accountId, string cardNumberMasked, DateOnly expiryDate, string status = "Active")
        {
            _cardId = cardId;
            _accountId = accountId;
            _cardNumberMasked = cardNumberMasked;
            _expiryDate = expiryDate;
            _status = status;
        }

        public int CardID { get { return _cardId; } set { _cardId = value; } }
        public int AccountID { get { return _accountId; } set { _accountId = value; } }
        public string CardNumberMasked { get { return _cardNumberMasked; } set { _cardNumberMasked = value; } }
        public DateOnly ExpiryDate { get { return _expiryDate; } set { _expiryDate = value; } }
        public string Status { get { return _status; } set { _status = value; } }

        public void Block()
        {
            _status = "Blocked";
        }

        public bool IsExpired()
        {
            return _expiryDate < DateOnly.FromDateTime(DateTime.Today);
        }

        public override string ToString()
        {
            return $"Card #{_cardId} | {_cardNumberMasked} | Status: {_status} | Expired: {IsExpired()}";
        }
    }

    public class FraudFlag
    {
        private int _flagId;
        private int _transactionId;
        private string _reason = "";
        private DateTime _flaggedOn;
        private bool _reviewed;

        public FraudFlag() { }

        public FraudFlag(int flagId, int transactionId, string reason, DateTime flaggedOn, bool reviewed = false)
        {
            _flagId = flagId;
            _transactionId = transactionId;
            _reason = reason;
            _flaggedOn = flaggedOn;
            _reviewed = reviewed;
        }

        public int FlagID { get { return _flagId; } set { _flagId = value; } }
        public int TransactionID { get { return _transactionId; } set { _transactionId = value; } }
        public string Reason { get { return _reason; } set { _reason = value; } }
        public DateTime FlaggedOn { get { return _flaggedOn; } set { _flaggedOn = value; } }
        public bool Reviewed { get { return _reviewed; } set { _reviewed = value; } }

        public void MarkReviewed()
        {
            if (_reviewed)
            {
                throw new InvalidOperationException("Already reviewed.");
            }
            _reviewed = true;
        }

        public override string ToString()
        {
            return $"Flag #{_flagId} | Txn #{_transactionId} | Reason: {_reason} | Reviewed: {_reviewed}";
        }
    }
}