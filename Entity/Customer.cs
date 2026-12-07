using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankSphere.Entity
{
    public class Customer
    {
        private int _customerId;
        private string _firstName = "";
        private string _lastName = "";
        private string _email = "";
        private string _nationalId = "";
        private List<Account> _accounts = new List<Account>();

        public Customer() { }

        public Customer(int customerId, string firstName, string lastName, string email, string nationalId)
        {
            _customerId = customerId;
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            _nationalId = nationalId;
        }

        public int CustomerID { get { return _customerId; } set { _customerId = value; } }
        public string FirstName { get { return _firstName; } set { _firstName = value; } }
        public string LastName { get { return _lastName; } set { _lastName = value; } }
        public string Email { get { return _email; } set { _email = value; } }
        public string NationalID { get { return _nationalId; } set { _nationalId = value; } }
        public List<Account> Accounts { get { return _accounts; } set { _accounts = value; } }

        public void OpenAccount(Account account)
        {
            if (account != null)
            {
                _accounts.Add(account);
            }
        }

        public override string ToString()
        {
            return $"Customer #{_customerId}: {_firstName} {_lastName} | Email: {_email} | NID: {_nationalId}";
        }
    }
}