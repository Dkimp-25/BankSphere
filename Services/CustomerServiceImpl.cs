using BankSphere.Dao;
using BankSphere.Entity;
using BankSphere.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Services
{
    public class CustomerServiceImpl : ICustomerDao
    {
        private List<Customer> _customers = new List<Customer>();
        private int _nextId = 1;

        public Customer RegisterCustomer(Customer customer)
        {
            foreach (var c in _customers)
            {
                if (c.NationalID == customer.NationalID || c.Email == customer.Email)
                {
                    throw new DuplicateCustomerException("Customer with same NationalID or Email already exists.");
                }
            }
            customer.CustomerID = _nextId++;
            _customers.Add(customer);
            return customer;
        }

        public Customer GetCustomerById(int customerId)
        {
            foreach (var c in _customers)
            {
                if (c.CustomerID == customerId) return c;
            }
            throw new Exception($"Customer #{customerId} not found.");
        }

        public Customer GetCustomerByNationalId(string nationalId)
        {
            foreach (var c in _customers)
            {
                if (c.NationalID == nationalId) return c;
            }
            throw new Exception($"Customer with NationalID {nationalId} not found.");
        }

        public bool UpdateCustomer(Customer customer)
        {
            Customer existing = GetCustomerById(customer.CustomerID);
            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.Email = customer.Email;
            return true;
        }

        public bool DeleteCustomer(int customerId)
        {
            Customer existing = GetCustomerById(customerId);
            return _customers.Remove(existing);
        }
    }
}
