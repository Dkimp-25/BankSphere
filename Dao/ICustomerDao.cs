using BankSphere.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Dao
{
    public interface ICustomerDao
    {
        Customer GetCustomerById(int customerId);
        Customer GetCustomerByNationalId(string nationalId);
        Customer RegisterCustomer(Customer customer);
        bool UpdateCustomer(Customer customer);
        bool DeleteCustomer(int customerId);
    }
}
