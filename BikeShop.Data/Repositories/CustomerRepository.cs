using BikeShop.Data.Models;
using BikeShop.Entities;
using BikeShop.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.Data.Repositories
{
    public class CustomerRepository
    {
        public List<CustomerListItem> GetCustomers(string firstName, string lastName, string email, string phone)
        {
            using var db = DatabaseHelper.CreateContext();
            var query = db.Customers.AsQueryable();

            if (firstName != "")
                query = query.Where(c => c.FirstName.Contains(firstName));

            if (lastName != "")
                query = query.Where(c => c.LastName.Contains(lastName));

            if (email != "")
                query = query.Where(c => c.EmailAddress != null && c.EmailAddress.Contains(email));

            if (phone != "")
                query = query.Where(c => c.Phone != null && c.Phone.Contains(phone));

            return query
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Select(c => new CustomerListItem
                {
                    CustomerId = c.CustomerId,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    CompanyName = c.CompanyName,
                    Phone = c.Phone,
                    EmailAddress = c.EmailAddress,
                    Purchases = c.SalesOrderHeaders.Count()
                })
                .ToList();
        }

        /// <summary>Gets one customer with their addresses.</summary>
        public Customer? GetCustomer(int customerId)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.Customers
                .Include(c => c.CustomerAddresses)
                    .ThenInclude(ca => ca.Address)
                .FirstOrDefault(c => c.CustomerId == customerId);
        }

        public bool EmailExists(string email, int? excludeCustomerId)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.Customers.Any(c => c.EmailAddress == email &&
                                         (excludeCustomerId == null || c.CustomerId != excludeCustomerId));
        }

        /// <summary>Adds the customer together with their address link (CustomerAddresses).</summary>
        public void AddCustomer(Customer customer)
        {
            using var db = DatabaseHelper.CreateContext();
            db.Customers.Add(customer);
            db.SaveChanges();
        }

        /// <summary>
        /// Updates the customer and the address with the given id.
        /// If addressId is null a new address is added for the customer.
        /// </summary>
        public bool UpdateCustomer(Customer updated, Address updatedAddress, string addressType, int? addressId)
        {
            using var db = DatabaseHelper.CreateContext();

            var customer = db.Customers
                .Include(c => c.CustomerAddresses)
                    .ThenInclude(ca => ca.Address)
                .FirstOrDefault(c => c.CustomerId == updated.CustomerId);

            if (customer == null)
            {
                return false;
            }

            customer.FirstName = updated.FirstName;
            customer.LastName = updated.LastName;
            customer.MiddleName = updated.MiddleName;
            customer.Title = updated.Title;
            customer.Suffix = updated.Suffix;
            customer.CompanyName = updated.CompanyName;
            customer.EmailAddress = updated.EmailAddress;
            customer.Phone = updated.Phone;
            customer.ModifiedDate = updated.ModifiedDate;

            var link = customer.CustomerAddresses.FirstOrDefault(ca => ca.AddressId == addressId);

            if (link == null)
            {
                customer.CustomerAddresses.Add(new CustomerAddress
                {
                    Address = updatedAddress,
                    AddressType = addressType,
                    Rowguid = Guid.NewGuid(),
                    ModifiedDate = updated.ModifiedDate
                });
            }
            else
            {
                link.Address.AddressLine1 = updatedAddress.AddressLine1;
                link.Address.AddressLine2 = updatedAddress.AddressLine2;
                link.Address.City = updatedAddress.City;
                link.Address.StateProvince = updatedAddress.StateProvince;
                link.Address.CountryRegion = updatedAddress.CountryRegion;
                link.Address.PostalCode = updatedAddress.PostalCode;
                link.Address.ModifiedDate = updated.ModifiedDate;
                link.AddressType = addressType;
                link.ModifiedDate = updated.ModifiedDate;
            }

            db.SaveChanges();
            return true;
        }

        public bool HasPurchases(int customerId)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.SalesOrderHeaders.Any(o => o.CustomerId == customerId);
        }

        /// <summary>Deletes the customer, their address links, and any address no one else uses.</summary>
        public bool DeleteCustomer(int customerId)
        {
            using var db = DatabaseHelper.CreateContext();

            var customer = db.Customers
                .Include(c => c.CustomerAddresses)
                    .ThenInclude(ca => ca.Address)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (customer == null)
            {
                return false;
            }

            foreach (var link in customer.CustomerAddresses.ToList())
            {
                int addressId = link.AddressId;
                db.CustomerAddresses.Remove(link);

                bool addressInUse =
                    db.CustomerAddresses.Any(ca => ca.AddressId == addressId && ca.CustomerId != customerId) ||
                    db.SalesOrderHeaders.Any(o => o.BillToAddressId == addressId || o.ShipToAddressId == addressId);

                if (!addressInUse)
                {
                    db.Addresses.Remove(link.Address);
                }
            }

            db.Customers.Remove(customer);
            db.SaveChanges();
            return true;
        }

        public List<PurchaseHistoryItem> GetPurchaseHistory(int customerId)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.SalesOrderHeaders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new PurchaseHistoryItem
                {
                    SalesOrderNumber = o.SalesOrderNumber,
                    OrderDate = o.OrderDate,
                    Items = o.SalesOrderDetails.Sum(d => (int?)d.OrderQty) ?? 0,
                    TotalDue = o.TotalDue
                })
                .ToList();
        }
    }
}
