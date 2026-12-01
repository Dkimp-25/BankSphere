using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankSphere.Entity
{
    public class Customer
    {
        private int _customerId;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _nationalId = string.Empty;
        private List<Account> _accounts = new();

        public Customer() { }

        public Customer(int customerId, string firstName, string lastName, string email, string nationalId)
        {
            _customerId = customerId;
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            _nationalId = nationalId;
        }

        public int CustomerID { get => _customerId; set => _customerId = value; }
        public string FirstName { get => _firstName; set => _firstName = value; }
        public string LastName { get => _lastName; set => _lastName = value; }
        public string Email { get => _email; set => _email = value; }
        public string NationalID { get => _nationalId; set => _nationalId = value; }
        public List<Account> Accounts { get => _accounts; set => _accounts = value; }

        public void OpenAccount(Account account)
        {
            if (account != null)
                _accounts.Add(account);
        }

        public override string ToString() =>
            $"Customer #{_customerId}: {_firstName} {_lastName} | Email: {_email} | NID: {_nationalId} | Accounts: {_accounts.Count}";
    }
}
