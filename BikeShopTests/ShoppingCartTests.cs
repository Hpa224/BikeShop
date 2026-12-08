using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public class ShoppingCartTests
    {
        private Product CreateProduct()
        {
            return new Product
            {
                ProductID = 1,
                ProductNumber = "TEST-001",
                Name = "Test Product",
                ListPrice = 100m
            };
        }

        [TestMethod]
        public void AddProductTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 2);

            Assert.AreEqual(1, cart.Items.Count);
            Assert.AreEqual(2, cart.Items[0].Quantity);
        }

        [TestMethod]
        public void AddDuplicateProductTest()
        {
            ShoppingCart cart = new ShoppingCart();
            Product product = CreateProduct();

            cart.Add(product, 2);
            cart.Add(product, 3);

            Assert.AreEqual(1, cart.Items.Count);
            Assert.AreEqual(5, cart.Items[0].Quantity);
        }

        [TestMethod]
        public void UpdateQuantityTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 2);
            cart.UpdateQuantity(1, 5);

            Assert.AreEqual(5, cart.Items[0].Quantity);
        }

        [TestMethod]
        public void RemoveProductTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 2);
            cart.Remove(1);

            Assert.IsTrue(cart.IsEmpty);
        }

        [TestMethod]
        public void ClearCartTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 2);
            cart.Clear();

            Assert.IsTrue(cart.IsEmpty);
        }

        [TestMethod]
        public void SubtotalTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 3);

            Assert.AreEqual(300m, cart.Subtotal);
        }

        [TestMethod]
        public void TaxTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 3);

            Assert.AreEqual(21m, cart.Tax);
        }

        [TestMethod]
        public void TotalTest()
        {
            ShoppingCart cart = new ShoppingCart();

            cart.Add(CreateProduct(), 3);

            Assert.AreEqual(321m, cart.Total);
        }

        [TestMethod]
        public void InvalidQuantityTest()
        {
            ShoppingCart cart = new ShoppingCart();

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => cart.Add(CreateProduct(), 0));
        }

        [TestMethod]
        public void MaximumQuantityExceededTest()
        {
            ShoppingCart cart = new ShoppingCart();
            Product product = CreateProduct();

            cart.Add(product, 999);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => cart.Add(product, 1));
        }
    }
}
