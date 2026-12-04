using BikeShop.Entities;
using BikeShop.Helpers;
using BikeShop.Data.Models;

namespace BikeShop.Data.Repositories
{
    public class ProductRepository
    {
        public List<ProductCategory> GetCategories()
        {
            using var db = DatabaseHelper.CreateContext();

            return db.ProductCategories
                .OrderBy(c => c.Name)
                .ToList();
        }

        public List<ProductListItem> GetProducts(string searchText, int? categoryId)
        {
            using var db = DatabaseHelper.CreateContext();
            var query = db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(p => p.Name.Contains(searchText.Trim()));
            }

            if (categoryId.HasValue && categoryId.Value != 0)
            {
                query = query.Where(p => p.ProductCategoryId == categoryId.Value);
            }

            return query
                .Select(p => new ProductListItem
                {
                    ProductId = p.ProductId,
                    ProductNumber = p.ProductNumber,
                    Name = p.Name,
                    ProductCategoryId = p.ProductCategoryId,
                    Category = p.ProductCategory != null
                        ? p.ProductCategory.Name
                        : "",
                    ListPrice = p.ListPrice
                })
                .ToList();
        }

        public void AddProduct(Product product)
        {
            using var db = DatabaseHelper.CreateContext();
            db.Products.Add(product);
            db.SaveChanges();
        }

        public bool UpdateProduct(Product updatedProduct)
        {
            using var db = DatabaseHelper.CreateContext();
            var product = db.Products.Find(updatedProduct.ProductId);

            if (product == null)
            {
                return false;
            }

            product.Name = updatedProduct.Name;
            product.ProductNumber = updatedProduct.ProductNumber;
            product.ProductCategoryId = updatedProduct.ProductCategoryId;
            product.StandardCost = updatedProduct.StandardCost;
            product.ListPrice = updatedProduct.ListPrice;
            product.Color = updatedProduct.Color;
            product.Size = updatedProduct.Size;
            product.ModifiedDate = updatedProduct.ModifiedDate;
            db.SaveChanges();
            return true;
        }

        public bool HasSales(int productId)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.SalesOrderDetails.Any(s => s.ProductId == productId);
        }

        public bool DeleteProduct(int productId)
        {
            using var db = DatabaseHelper.CreateContext();

            var product = db.Products.Find(productId);

            if (product == null)
            {
                return false;
            }

            db.Products.Remove(product);
            db.SaveChanges();

            return true;
        }
    }
}
