using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public class TransactionServiceImpl : ITransactionService
    {
        private IAccountService _accountService;
        private IFraudDetectionService _fraudService;
        private List<Transaction> _transactions = new List<Transaction>();
        private int _nextTxnId = 1;

        public TransactionServiceImpl(IAccountService accountService, IFraudDetectionService fraudService)
        {
            _accountService = accountService;
            _fraudService = fraudService;
        }

        public Transaction Deposit(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Deposit amount must be > 0.");

            Account acc = _accountService.GetAccountById(accountId);
            if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

            acc.Deposit(amount);
            Transaction txn = new Transaction(_nextTxnId++, accountId, "Deposit", amount, DateTime.Now);
            _transactions.Add(txn);
            _fraudService.Evaluate(txn);
            return txn;
        }

        public Transaction Withdraw(int accountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Withdrawal amount must be > 0.");

            Account acc = _accountService.GetAccountById(accountId);
            if (acc.Status != "Active") throw new AccountFrozenException($"Account #{accountId} is {acc.Status}.");

            try
            {
                acc.Withdraw(amount);
            }
            catch (InvalidOperationException ex)
            {
                throw new InsufficientBalanceException(ex.Message);
            }

            Transaction txn = new Transaction(_nextTxnId++, accountId, "Withdrawal", amount, DateTime.Now);
            _transactions.Add(txn);
            _fraudService.Evaluate(txn);
            return txn;
        }

        public Transaction Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new InvalidTransactionAmountException("Transfer amount must be > 0.");

            Account fromAcc = _accountService.GetAccountById(fromAccountId);
            Account toAcc = _accountService.GetAccountById(toAccountId);

            if (fromAcc.Status != "Active") throw new AccountFrozenException($"Source Account #{fromAccountId} is {fromAcc.Status}.");
            if (toAcc.Status != "Active") throw new AccountFrozenException($"Destination Account #{toAccountId} is {toAcc.Status}.");

            try
            {
                fromAcc.Withdraw(amount);
            }
            catch (InvalidOperationException ex)
            {
                throw new InsufficientBalanceException(ex.Message);
            }

            toAcc.Deposit(amount);

            TransferTransaction txn = new TransferTransaction(_nextTxnId++, fromAccountId, toAccountId, amount, DateTime.Now);
            _transactions.Add(txn);
            _fraudService.Evaluate(txn);
            return txn;
        }

        public List<Transaction> GetStatement(int accountId, DateTime from, DateTime to)
        {
            _accountService.GetAccountById(accountId); // Verify account exists
            List<Transaction> list = new List<Transaction>();
            foreach (var t in _transactions)
            {
                if (t.AccountID == accountId && t.TransactionDate >= from && t.TransactionDate <= to)
                {
                    list.Add(t);
                }
            }
            return list;
        }

        public List<Transaction> GetAllTransactions() => _transactions;
    }
}
