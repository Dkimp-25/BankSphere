using BankSphere.Entity;
using System.Collections.Generic;

namespace BankSphere.Services
{
    public interface IFraudDetection
    {
        FraudFlag? Evaluate(Transaction transaction);
        List<FraudFlag> GetUnreviewedFlags();
        List<FraudFlag> GetReviewedFlags();
        bool ReviewFlag(int flagId);
    }
}