using BikeShop.Data.Models;
using BikeShop.Entities;
using BikeShop.Helpers;

namespace BikeShop.Data.Repositories
{
    public class OrderRepository
    {
        /// <summary>Products still being sold whose name or product number contains the text.</summary>
        public List<ProductListItem> SearchProducts(string searchText)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.Products
                .Where(p => p.Name.Contains(searchText) || p.ProductNumber.Contains(searchText))
                .Where(p => p.SellEndDate == null && p.DiscontinuedDate == null)
                .OrderBy(p => p.Name)
                .Select(p => new ProductListItem
                {
                    ProductId = p.ProductId,
                    ProductNumber = p.ProductNumber,
                    Name = p.Name,
                    ProductCategoryId = p.ProductCategoryId,
                    ListPrice = p.ListPrice
                })
                .ToList();
        }

        /// <summary>Saves the order header and its detail lines in one transaction.</summary>
        public void AddOrder(SalesOrderHeader order)
        {
            using var db = DatabaseHelper.CreateContext();
            using var transaction = db.Database.BeginTransaction();

            bool onlineOrder = order.OnlineOrderFlag;

            db.SalesOrderHeaders.Add(order);
            db.SaveChanges();

            // OnlineOrderFlag has a database default of 1, and EF does not send
            // false on insert, so it is set again after the order is saved.
            if (!onlineOrder)
            {
                order.OnlineOrderFlag = false;
                db.Entry(order).Property(o => o.OnlineOrderFlag).IsModified = true;
                db.SaveChanges();
            }

            transaction.Commit();
        }
    }
}
