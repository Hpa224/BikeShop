using System;
using System.Collections.Generic;
using System.Text;
using BikeShop.Business.Services;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public class SaleServiceTests
    {
        [TestMethod]
        public void CurrentOrderDateTest()
        {
            SaleService service = new SaleService();

            Assert.IsTrue(
                service.IsValidOrderDate(DateTime.Today));
        }

        [TestMethod]
        public void OldestValidOrderDateTest()
        {
            SaleService service = new SaleService();

            Assert.IsTrue(
                service.IsValidOrderDate(DateTime.Today.AddDays(-30)));
        }

        [TestMethod]
        public void ExpiredOrderDateTest()
        {
            SaleService service = new SaleService();

            Assert.IsFalse(
                service.IsValidOrderDate(DateTime.Today.AddDays(-31)));
        }

        [TestMethod]
        public void FutureOrderDateTest()
        {
            SaleService service = new SaleService();

            Assert.IsFalse(
                service.IsValidOrderDate(DateTime.Today.AddDays(1)));
        }

        [TestMethod]
        public void EmptyCartTest()
        {
            SaleService service = new SaleService();
            ShoppingCart cart = new ShoppingCart();

            Assert.ThrowsExactly<ArgumentException>(
                () => service.CompleteSale(cart, 1, DateTime.Today));
        }

        [TestMethod]
        public void EmptyProductSearchTest()
        {
            SaleService service = new SaleService();

            Assert.ThrowsExactly<ArgumentException>(
                () => service.SearchProducts(""));
        }
    }
}
