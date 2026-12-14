using NUnit.Framework;
using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Services;
using System;

namespace BankSphere.Tests
{
    [TestFixture]
    public class CustomerTests
    {
        private CustomerServiceImpl _customerService = null!;

        [SetUp]
        public void Setup()
        {
            _customerService = new CustomerServiceImpl();
        }

        // TC04: Register a customer with a national ID that already exists
        [Test]
        public void TC04_RegisterCustomer_DuplicateNationalId_ThrowsDuplicateCustomer()
        {
            _customerService.RegisterCustomer(new Customer(0, "Arun", "Kumar", "arun@test.com", "NID101"));

            Assert.Throws<DuplicateCustomerException>(() =>
                _customerService.RegisterCustomer(new Customer(0, "Ravi", "Raj", "ravi@test.com", "NID101")));
        }

        // TC17: Update Customer details successfully
        [Test]
        public void TC17_UpdateCustomer_ValidCustomer_UpdatesNameAndEmail()
        {
            Customer cust = _customerService.RegisterCustomer(new Customer(0, "Karthik", "S", "karthik@test.com", "NID202"));
            cust.FirstName = "Karthikeyan";
            cust.Email = "karthik.new@test.com";

            bool updated = _customerService.UpdateCustomer(cust);

            Assert.That(updated, Is.True);
            Assert.That(_customerService.GetCustomerById(cust.CustomerID).FirstName, Is.EqualTo("Karthikeyan"));
        }

        // TC18: Delete Customer removes record from repository
        [Test]
        public void TC18_DeleteCustomer_ExistingCustomer_DeletesSuccessfully()
        {
            Customer cust = _customerService.RegisterCustomer(new Customer(0, "Meena", "R", "meena@test.com", "NID303"));

            bool deleted = _customerService.DeleteCustomer(cust.CustomerID);

            Assert.That(deleted, Is.True);
            Assert.Throws<Exception>(() => _customerService.GetCustomerById(cust.CustomerID));
        }

        // TC21: Get Customer By National ID returns matching customer
        [Test]
        public void TC21_GetCustomerByNationalId_ExistingId_ReturnsCustomer()
        {
            _customerService.RegisterCustomer(new Customer(0, "Divya", "M", "divya@test.com", "NID505"));

            Customer found = _customerService.GetCustomerByNationalId("NID505");

            Assert.That(found.FirstName, Is.EqualTo("Divya"));
            Assert.That(found.Email, Is.EqualTo("divya@test.com"));
        }
    }
}