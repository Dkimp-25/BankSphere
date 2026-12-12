using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public interface IFraudDetectionDao
    {
        FraudFlag? Evaluate(Transaction transaction);
        List<FraudFlag> GetUnreviewedFlags();
        List<FraudFlag> GetReviewedFlags();
        bool ReviewFlag(int flagId);
    }
}
