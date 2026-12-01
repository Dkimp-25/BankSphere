using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class Card
    {
        private int _cardId;
        private int _accountId;
        private string _cardNumberMasked = string.Empty;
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

        public int CardID { get => _cardId; set => _cardId = value; }
        public int AccountID { get => _accountId; set => _accountId = value; }
        public string CardNumberMasked { get => _cardNumberMasked; set => _cardNumberMasked = value; }
        public DateOnly ExpiryDate { get => _expiryDate; set => _expiryDate = value; }
        public string Status { get => _status; set => _status = value; }

        public void Block() => _status = "Blocked";

        public bool IsExpired() => _expiryDate < DateOnly.FromDateTime(DateTime.Today);

        public override string ToString() =>
            $"Card #{_cardId} | Acc #{_accountId} | {_cardNumberMasked} | Exp: {_expiryDate} | Status: {_status} | Expired: {IsExpired()}";
    }

    public class FraudFlag
    {
        private int _flagId;
        private int _transactionId;
        private string _reason = string.Empty;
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

        public int FlagID { get => _flagId; set => _flagId = value; }
        public int TransactionID { get => _transactionId; set => _transactionId = value; }
        public string Reason { get => _reason; set => _reason = value; }
        public DateTime FlaggedOn { get => _flaggedOn; set => _flaggedOn = value; }
        public bool Reviewed { get => _reviewed; set => _reviewed = value; }

        public void MarkReviewed()
        {
            if (_reviewed)
                throw new InvalidOperationException($"FraudFlag #{_flagId} is already reviewed.");
            _reviewed = true;
        }

        public override string ToString() =>
            $"Flag #{_flagId} | Txn #{_transactionId} | Reason: {_reason} | Reviewed: {_reviewed}";
    }
}
