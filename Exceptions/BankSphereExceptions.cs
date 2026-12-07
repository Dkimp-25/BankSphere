using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Exceptions
{
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }

    public class InvalidTransactionAmountException : Exception
    {
        public InvalidTransactionAmountException(string message) : base(message) { }
    }

    public class AccountFrozenException : Exception
    {
        public AccountFrozenException(string message) : base(message) { }
    }

    public class DuplicateCustomerException : Exception
    {
        public DuplicateCustomerException(string message) : base(message) { }
    }

    public class CardExpiredException : Exception
    {
        public CardExpiredException(string message) : base(message) { }
    }

    public class AccountNotFoundException : Exception
    {
        public AccountNotFoundException(string message) : base(message) { }
    }

    public class SuspiciousActivityException : Exception
    {
        public SuspiciousActivityException(string message) : base(message) { }
    }

    public class DatabaseConnectionException : Exception
    {
        public DatabaseConnectionException(string message) : base(message) { }
    }
}
