using BikeShop.Data.Models;
using BikeShop.Data.Repositories;

namespace BikeShop.Business.Services
{
    public class SaleService
    {
        private const string ShipMethodInStore = "IN STORE";
        private const byte StatusShipped = 5;      // 5 = Shipped (the customer leaves with the items)
        private const int DaysBackAllowed = 30;

        public List<CustomerListItem> GetCustomers()
        {
            CustomerRepository repository = new CustomerRepository();
            return repository.GetCustomers("", "", "", "");
        }

        /// <summary>Searches products by partial name or product number.</summary>
        public List<BikeShop.Models.Product> SearchProducts(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                throw new ArgumentException("Please enter part of a product name.");

            OrderRepository repository = new OrderRepository();
            return repository.SearchProducts(searchText.Trim())
                .Select(p => new BikeShop.Models.Product
                {
                    ProductID = p.ProductId,
                    ProductNumber = p.ProductNumber,
                    Name = p.Name,
                    ListPrice = p.ListPrice
                })
                .ToList();
        }

        public bool IsValidOrderDate(DateTime orderDate)
        {
            return orderDate.Date <= DateTime.Today && orderDate.Date >= DateTime.Today.AddDays(-DaysBackAllowed);
        }

        /// <summary>
        /// Saves the cart as a sales order and returns the order for the receipt.
        /// </summary>
        public BikeShop.Models.SalesOrder CompleteSale(BikeShop.Models.ShoppingCart cart, int customerId, DateTime orderDate)
        {
            if (cart.IsEmpty)
                throw new ArgumentException("The cart is empty. Add at least one product before completing the sale.");

            if (!IsValidOrderDate(orderDate))
                throw new ArgumentException($"The order date must be within the last {DaysBackAllowed} days.");

            CustomerService customerService = new CustomerService();
            BikeShop.Entities.Customer? customer = customerService.GetCustomer(customerId);

            if (customer == null)
                throw new ArgumentException("That customer no longer exists. Please select another customer.");

            BikeShop.Entities.Address? address = customerService.GetMainAddress(customer)?.Address;

            DateTime now = DateTime.Now;
            DateTime orderDateTime = orderDate.Date + now.TimeOfDay;

            var order = new BikeShop.Entities.SalesOrderHeader
            {
                RevisionNumber = 0,
                OrderDate = orderDateTime,
                DueDate = orderDateTime.AddDays(7),
                ShipDate = orderDateTime,
                Status = StatusShipped,
                OnlineOrderFlag = false,
                CustomerId = customer.CustomerId,
                BillToAddressId = address?.AddressId,
                ShipToAddressId = address?.AddressId,
                ShipMethod = ShipMethodInStore,
                SubTotal = cart.Subtotal,
                TaxAmt = cart.Tax,
                Freight = 0m,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = now
            };

            foreach (BikeShop.Models.CartItem item in cart.Items)
            {
                order.SalesOrderDetails.Add(new BikeShop.Entities.SalesOrderDetail
                {
                    ProductId = item.Product.ProductID,
                    OrderQty = (short)item.Quantity,
                    UnitPrice = item.UnitPrice,
                    UnitPriceDiscount = 0m,
                    Rowguid = Guid.NewGuid(),
                    ModifiedDate = now
                });
            }

            OrderRepository repository = new OrderRepository();
            repository.AddOrder(order);

            cart.Customer = ToReceiptCustomer(customer, address);
            return BikeShop.Models.SalesOrder.CreateFromCart(cart, order.SalesOrderId, order.OrderDate);
        }

        /// <summary>The receipt uses the Customer model, so the saved customer is copied into one.</summary>
        private BikeShop.Models.Customer ToReceiptCustomer(BikeShop.Entities.Customer customer, BikeShop.Entities.Address? address)
        {
            var result = new BikeShop.Models.Customer
            {
                CustomerID = customer.CustomerId,
                Title = customer.Title,
                FirstName = customer.FirstName,
                MiddleName = customer.MiddleName,
                LastName = customer.LastName,
                Suffix = customer.Suffix,
                CompanyName = customer.CompanyName,
                EmailAddress = customer.EmailAddress,
                Phone = customer.Phone
            };

            if (address != null)
            {
                result.Address = new BikeShop.Models.Address
                {
                    AddressID = address.AddressId,
                    AddressLine1 = address.AddressLine1,
                    AddressLine2 = address.AddressLine2,
                    City = address.City,
                    StateProvince = address.StateProvince,
                    CountryRegion = address.CountryRegion,
                    PostalCode = address.PostalCode
                };
            }

            return result;
        }
    }
}
