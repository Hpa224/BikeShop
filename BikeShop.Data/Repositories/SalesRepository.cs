using BikeShop.Data.Models;
using BikeShop.Helpers;

namespace BikeShop.Data.Repositories
{
    public class SalesRepository
    {
        public List<SalesReportItem> GetSales(DateTime startDate, DateTime endDate)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.SalesOrderDetails
                .Where(s => s.SalesOrder.OrderDate >= startDate &&
                            s.SalesOrder.OrderDate < endDate)
                .Select(s => new SalesReportItem
                {
                    SalesOrderNumber = s.SalesOrder.SalesOrderNumber,
                    OrderDate = s.SalesOrder.OrderDate,
                    ProductNumber = s.Product.ProductNumber,
                    Name = s.Product.Name,
                    OrderQty = s.OrderQty,
                    LineTotal = s.LineTotal
                })
                .OrderBy(s => s.OrderDate)
                .ToList();
        }
    }
}