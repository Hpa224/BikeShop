using System;
using System.Collections.Generic;
using System.Text;
using BikeShop.Business.Services;
using BikeShop.Entities;

namespace BikeShopTests
{
    [TestClass]
    public class CustomerServiceTests
    {
        [TestMethod]
        public void ValidEmailTest()
        {
            CustomerService service = new CustomerService();

            Assert.IsTrue(
                service.IsValidEmail("customer@example.com"));
        }

        [TestMethod]
        public void InvalidEmailTest()
        {
            CustomerService service = new CustomerService();

            Assert.IsFalse(
                service.IsValidEmail("customerexample.com"));
        }

        [TestMethod]
        public void EmptyEmailTest()
        {
            CustomerService service = new CustomerService();

            Assert.IsFalse(service.IsValidEmail(""));
        }

        [TestMethod]
        public void MainOfficeAddressTest()
        {
            CustomerService service = new CustomerService();
            Customer customer = new Customer();

            CustomerAddress shipping = new CustomerAddress
            {
                AddressType = "Shipping"
            };

            CustomerAddress mainOffice = new CustomerAddress
            {
                AddressType = "Main Office"
            };

            customer.CustomerAddresses.Add(shipping);
            customer.CustomerAddresses.Add(mainOffice);

            Assert.AreSame(
                mainOffice, service.GetMainAddress(customer));
        }

        [TestMethod]
        public void AlternativeAddressTest()
        {
            CustomerService service = new CustomerService();
            Customer customer = new Customer();

            CustomerAddress shipping = new CustomerAddress
            {
                AddressType = "Shipping"
            };

            customer.CustomerAddresses.Add(shipping);

            Assert.AreSame(
                shipping, service.GetMainAddress(customer));
        }

        [TestMethod]
        public void NoAddressTest()
        {
            CustomerService service = new CustomerService();
            Customer customer = new Customer();

            Assert.IsNull(service.GetMainAddress(customer));
        }
    }
}
