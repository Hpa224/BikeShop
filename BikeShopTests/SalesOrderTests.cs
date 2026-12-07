using BikeShop.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;

namespace BikeShopTests
{
    [TestClass]
    public class SalesOrderTests
    {
        private SalesOrder CreateTestOrder()
        {
            SalesOrder order = new SalesOrder();

            order.Details.Add(new SalesOrderDetail
            {
                UnitPrice = 100m,
                OrderQty = 2
            });

            order.Details.Add(new SalesOrderDetail
            {
                UnitPrice = 50m,
                OrderQty = 3
            });

            order.Freight = 10m;

            return order;
        }

        [TestMethod]
        public void OrderLineTotalTest()
        {
            SalesOrderDetail detail = new SalesOrderDetail
            {
                UnitPrice = 100m,
                OrderQty = 3
            };

            Assert.AreEqual(300m, detail.LineTotal);
        }

        [TestMethod]
        public void OrderDiscountTest()
        {
            SalesOrderDetail detail = new SalesOrderDetail
            {
                UnitPrice = 100m,
                OrderQty = 2,
                UnitPriceDiscount = 0.10m
            };

            Assert.AreEqual(180m, detail.LineTotal);
        }

        [TestMethod]
        public void OrderSubtotalTest()
        {
            SalesOrder order = CreateTestOrder();

            Assert.AreEqual(350m, order.SubTotal);
        }

        [TestMethod]
        public void OrderTaxTest()
        {
            SalesOrder order = CreateTestOrder();

            Assert.AreEqual(24.50m, order.TaxAmt);
        }

        [TestMethod]
        public void OrderTotalTest()
        {
            SalesOrder order = CreateTestOrder();

            Assert.AreEqual(384.50m, order.TotalDue);
        }

        [TestMethod]
        public void OrderItemCountTest()
        {
            SalesOrder order = CreateTestOrder();

            Assert.AreEqual(5, order.ItemCount);
        }
    }
}
