namespace BikeShop.Data.Models
{
    public class ProductListItem
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; } = "";
        public string Name { get; set; } = "";
        public int? ProductCategoryId { get; set; }
        public string Category { get; set; } = "";
        public decimal ListPrice { get; set; }
    }

}