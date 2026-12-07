namespace BikeShop.Data.Models
{
    public class PurchaseHistoryItem
    {
        public string SalesOrderNumber { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public int Items { get; set; }
        public decimal TotalDue { get; set; }
    }
}
