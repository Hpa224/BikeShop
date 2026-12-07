using BikeShop.Data.Models;
using BikeShop.Data.Repositories;
using BikeShop.Entities;
using BikeShop.Helpers;

namespace BikeShop.Business.Services
{
    public class ProductService
    {
        public List<ProductCategory> GetCategories()
        {
            ProductRepository repository = new ProductRepository();
            return repository.GetCategories();
        }

        public List<ProductListItem> GetProducts(string searchText, int? categoryId)
        {
            ProductRepository repository = new ProductRepository();
            return repository.GetProducts(searchText, categoryId);
        }
        public Product? GetProduct(int productId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Products.Find(productId);
        }

        public void AddProduct(Product product)
        {
            ValidateProduct(product);
            product.SellStartDate = DateTime.Now;
            ProductRepository repository = new ProductRepository();
            repository.AddProduct(product);
        }

        public bool UpdateProduct(Product product)
        {
            ValidateProduct(product);
            product.ModifiedDate = DateTime.Now;
            ProductRepository repository = new ProductRepository();
            return repository.UpdateProduct(product);
        }

        public bool CanDeleteProduct(int productId)
        {
            ProductRepository repository = new ProductRepository();
            return !repository.HasSales(productId);
        }

        public bool DeleteProduct(int productId)
        {
            if (!CanDeleteProduct(productId))
            {
                return false;
            }

            ProductRepository repository = new ProductRepository();
            return repository.DeleteProduct(productId);
        }

        public bool IsValidProductName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        public bool IsValidProductNumber(string number)
        {
            return !string.IsNullOrWhiteSpace(number);
        }

        public bool IsValidCategory(int? categoryId)
        {
            return categoryId.HasValue && categoryId.Value > 0;
        }

        public bool IsValidStandardCost(decimal cost)
        {
            return cost > 0;
        }

        public bool IsValidListPrice(decimal price)
        {
            return price >= 0;
        }

        private void ValidateProduct(Product product)
        {
            if (!IsValidProductName(product.Name))
                throw new ArgumentException("Please enter a product name.");

            if (!IsValidProductNumber(product.ProductNumber))
                throw new ArgumentException("Please enter a product number.");

            if (!IsValidCategory(product.ProductCategoryId))
                throw new ArgumentException("Please select a product category.");

            if (!IsValidStandardCost(product.StandardCost))
                throw new ArgumentException("Please enter a valid standard cost.");

            if (!IsValidListPrice(product.ListPrice))
                throw new ArgumentException("Please enter a valid list price.");
        }
    }
}