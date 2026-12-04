using BikeShop.Data.Models;
using BikeShop.Data.Repositories;

namespace BikeShop.Business.Services
{
    public class ReportService
    {
        public List<SalesReportItem> GetSales(DateTime startDate, DateTime endDate)
        {
            SalesRepository repository = new SalesRepository();
            return repository.GetSales(startDate, endDate);
        }

        public int GetOrderCount(List<SalesReportItem> sales)
        {
            return sales.Select(s => s.SalesOrderNumber).Distinct().Count();
        }

        public decimal GetTotalSales(List<SalesReportItem> sales)
        {
            return sales.Sum(s => s.LineTotal);
        }

        public int GetItemsSold(List<SalesReportItem> sales)
        {
            return sales.Sum(s => s.OrderQty);
        }
    }
}