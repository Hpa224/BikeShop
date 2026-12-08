using System.Text.RegularExpressions;
using BikeShop.Data.Models;
using BikeShop.Data.Repositories;
using BikeShop.Entities;

namespace BikeShop.Business.Services
{
    public class CustomerService
    {
        public List<CustomerListItem> GetCustomers(string firstName, string lastName, string email, string phone)
        {
            CustomerRepository repository = new CustomerRepository();
            return repository.GetCustomers(firstName.Trim(), lastName.Trim(), email.Trim(), phone.Trim());
        }

        public Customer? GetCustomer(int customerId)
        {
            CustomerRepository repository = new CustomerRepository();
            return repository.GetCustomer(customerId);
        }

        /// <summary>The customer's Main Office address, or the first address on file.</summary>
        public CustomerAddress? GetMainAddress(Customer customer)
        {
            return customer.CustomerAddresses.FirstOrDefault(ca => ca.AddressType == "Main Office")
                ?? customer.CustomerAddresses.FirstOrDefault();
        }

        public int AddCustomer(Customer customer, Address address, string addressType)
        {
            ValidateCustomer(customer, address, addressType, null);

            DateTime now = DateTime.Now;
            customer.NameStyle = false;
            // Customers do not log in to this application, but these columns are required
            customer.PasswordHash = "";
            customer.PasswordSalt = "";
            customer.Rowguid = Guid.NewGuid();
            customer.ModifiedDate = now;

            address.Rowguid = Guid.NewGuid();
            address.ModifiedDate = now;

            customer.CustomerAddresses.Add(new CustomerAddress
            {
                Address = address,
                AddressType = addressType,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = now
            });

            CustomerRepository repository = new CustomerRepository();
            repository.AddCustomer(customer);
            return customer.CustomerId;
        }

        public bool UpdateCustomer(Customer customer, Address address, string addressType, int? addressId)
        {
            ValidateCustomer(customer, address, addressType, customer.CustomerId);

            customer.ModifiedDate = DateTime.Now;
            address.Rowguid = Guid.NewGuid();
            address.ModifiedDate = customer.ModifiedDate;

            CustomerRepository repository = new CustomerRepository();
            return repository.UpdateCustomer(customer, address, addressType, addressId);
        }

        /// <summary>Sales orders must keep their customer, so customers with purchases cannot be deleted.</summary>
        public bool CanDeleteCustomer(int customerId)
        {
            CustomerRepository repository = new CustomerRepository();
            return !repository.HasPurchases(customerId);
        }

        public bool DeleteCustomer(int customerId)
        {
            if (!CanDeleteCustomer(customerId))
            {
                return false;
            }

            CustomerRepository repository = new CustomerRepository();
            return repository.DeleteCustomer(customerId);
        }

        public List<PurchaseHistoryItem> GetPurchaseHistory(int customerId)
        {
            CustomerRepository repository = new CustomerRepository();
            return repository.GetPurchaseHistory(customerId);
        }

        public bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email.Trim(), @"^[\w\.\-+]+@[\w\-]+(\.[\w\-]+)+$");
        }

        public bool IsUniqueEmail(string email, int? customerId)
        {
            CustomerRepository repository = new CustomerRepository();
            return !repository.EmailExists(email.Trim(), customerId);
        }

        private void ValidateCustomer(Customer customer, Address address, string addressType, int? customerId)
        {
            if (string.IsNullOrWhiteSpace(customer.FirstName))
                throw new ArgumentException("Please enter a first name.");

            if (string.IsNullOrWhiteSpace(customer.LastName))
                throw new ArgumentException("Please enter a last name.");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new ArgumentException("Please enter a phone number.");

            string email = customer.EmailAddress ?? "";

            if (!IsValidEmail(email))
                throw new ArgumentException("Please enter a valid email address.");

            if (!IsUniqueEmail(email, customerId))
                throw new ArgumentException("Another customer already uses this email address.");

            if (string.IsNullOrWhiteSpace(addressType))
                throw new ArgumentException("Please select an address type.");

            if (string.IsNullOrWhiteSpace(address.AddressLine1))
                throw new ArgumentException("Please enter an address.");

            if (string.IsNullOrWhiteSpace(address.City))
                throw new ArgumentException("Please enter a city.");

            if (string.IsNullOrWhiteSpace(address.StateProvince))
                throw new ArgumentException("Please enter a state.");

            if (string.IsNullOrWhiteSpace(address.PostalCode))
                throw new ArgumentException("Please enter a zip code.");

            if (string.IsNullOrWhiteSpace(address.CountryRegion))
                throw new ArgumentException("Please select a country.");
        }
    }
}
