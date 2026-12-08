namespace BikeShop.Data.Models
{
    public class SalesReportItem
    {
        public string SalesOrderNumber { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public string ProductNumber { get; set; } = "";
        public string Name { get; set; } = "";
        public short OrderQty { get; set; }
        public decimal LineTotal { get; set; }
    }
}