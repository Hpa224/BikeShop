namespace BikeShop.Data.Models
{
    public class CustomerListItem
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? CompanyName { get; set; }
        public string? Phone { get; set; }
        public string? EmailAddress { get; set; }
        public int Purchases { get; set; }
    }
}
