using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class ReportGenerator
    {
        private ITransactionService _txnService;
        private IFraudDetectionService _fraudService;

        public ReportGenerator(ITransactionService txnService, IFraudDetectionService fraudService)
        {
            _txnService = txnService;
            _fraudService = fraudService;
        }

        public void PrintAccountStatement(int accountId, DateTime from, DateTime to)
        {
            Console.WriteLine($"\n--- Statement for Account #{accountId} ---");
            var list = _txnService.GetStatement(accountId, from, to);
            if (list.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }
            foreach (var t in list)
            {
                Console.WriteLine(t);
            }
        }

        public void PrintUnreviewedFraudFlags()
        {
            Console.WriteLine("\n--- Unreviewed Fraud Flags ---");
            var flags = _fraudService.GetUnreviewedFlags();
            if (flags.Count == 0)
            {
                Console.WriteLine("No unreviewed fraud flags.");
                return;
            }
            foreach (var f in flags)
            {
                Console.WriteLine(f);
            }
        }
    }
}
