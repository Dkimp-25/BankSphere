using BankSphere.Dao;
using BankSphere.Entity;
using System;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public class FraudDetectionServiceImpl : IFraudDetectionDao
    {
        private List<FraudFlag> _flags = new List<FraudFlag>();
        private List<Transaction> _recentTransactions = new List<Transaction>();
        private int _nextFlagId = 1;

        public FraudFlag? Evaluate(Transaction transaction)
        {
            _recentTransactions.Add(transaction);

            // Rule 1: High amount > Rs.50,000
            if (transaction.Amount > 50000m)
            {
                FraudFlag flag = new FraudFlag(_nextFlagId++, transaction.TransactionID, "High value transaction (> Rs.50,000)", DateTime.Now);
                _flags.Add(flag);
                return flag;
            }

            // Rule 2: 3 or more transfers from same account within 10 minutes
            if (transaction.TransactionType == "Transfer")
            {
                int count = 0;
                foreach (var t in _recentTransactions)
                {
                    double minutesDiff = (transaction.TransactionDate - t.TransactionDate).TotalMinutes;
                    if (t.AccountID == transaction.AccountID &&
                        t.TransactionType == "Transfer" &&
                        minutesDiff >= 0 &&
                        minutesDiff <= 10)
                    {
                        count++;
                    }
                }

                if (count >= 3)
                {
                    FraudFlag flag = new FraudFlag(_nextFlagId++, transaction.TransactionID, "3+ rapid transfers within 10 minutes", DateTime.Now);
                    _flags.Add(flag);
                    return flag;
                }
            }

            return null;
        }

        public List<FraudFlag> GetReviewedFlags()
        {
            List<FraudFlag> reviewed = new List<FraudFlag>();
            foreach (var f in _flags)
            {
                if (f.Reviewed) reviewed.Add(f);
            }
            return reviewed;
        }

        public List<FraudFlag> GetUnreviewedFlags()
        {
            List<FraudFlag> unreviewed = new List<FraudFlag>();
            foreach (var f in _flags)
            {
                if (!f.Reviewed) unreviewed.Add(f);
            }
            return unreviewed;
        }

        public bool ReviewFlag(int flagId)
        {
            foreach (var f in _flags)
            {
                if (f.FlagID == flagId)
                {
                    f.MarkReviewed();
                    return true;
                }
            }
            return false;
        }
    }
}