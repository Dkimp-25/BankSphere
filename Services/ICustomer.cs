using BankSphere.Entity;

namespace BankSphere.Services
{
    public interface ICustomer
    {
        Customer RegisterCustomer(Customer customer);
        Customer GetCustomerById(int customerId);
        Customer GetCustomerByNationalId(string nationalId);
        bool UpdateCustomer(Customer customer);
        bool DeleteCustomer(int customerId);
    }
}