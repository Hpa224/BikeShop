using BikeShop.Business.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public sealed class ProductServiceTests
    {
        private readonly ProductService service = new ProductService();

        [TestMethod]
        public void ValidProductNameTest()
        {
            Assert.IsTrue(service.IsValidProductName("Mountain Bike"));
        }

        [TestMethod]
        public void EmptyProductNameTest()
        {
            Assert.IsFalse(service.IsValidProductName(""));
        }

        [TestMethod]
        public void ValidProductNumberTest()
        {
            Assert.IsTrue(service.IsValidProductNumber("BK-123"));
        }

        [TestMethod]
        public void EmptyProductNumberTest()
        {
            Assert.IsFalse(service.IsValidProductNumber(""));
        }

        [TestMethod]
        public void ValidCategoryTest()
        {
            Assert.IsTrue(service.IsValidCategory(1));
        }

        [TestMethod]
        public void InvalidCategoryTest()
        {
            Assert.IsFalse(service.IsValidCategory(0));
        }

        [TestMethod]
        public void ValidStandardCostTest()
        {
            Assert.IsTrue(service.IsValidStandardCost(100m));
        }

        [TestMethod]
        public void InvalidStandardCostTest()
        {
            Assert.IsFalse(service.IsValidStandardCost(0m));
        }

        [TestMethod]
        public void ValidListPriceTest()
        {
            Assert.IsTrue(service.IsValidListPrice(150m));
        }

        [TestMethod]
        public void InvalidListPriceTest()
        {
            Assert.IsFalse(service.IsValidListPrice(-1m));
        }
    }
}
