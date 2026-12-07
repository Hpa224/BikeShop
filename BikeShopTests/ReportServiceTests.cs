using BikeShop.Business.Services;
using BikeShop.Data.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public class ReportServiceTests
    {
        private readonly ReportService service = new ReportService();

        private readonly List<SalesReportItem> sales = new()
        {
            new SalesReportItem
            {
                SalesOrderNumber = "SO100",
                OrderQty = 2,
                LineTotal = 200m
            },
            new SalesReportItem
            {
                SalesOrderNumber = "SO100",
                OrderQty = 3,
                LineTotal = 150m
            },
            new SalesReportItem
            {
                SalesOrderNumber = "SO101",
                OrderQty = 1,
                LineTotal = 75m
            }
        };

        [TestMethod]
        public void TotalSalesTest()
        {
            Assert.AreEqual(425m, service.GetTotalSales(sales));
        }

        [TestMethod]
        public void OrderCountTest()
        {
            Assert.AreEqual(2, service.GetOrderCount(sales));
        }

        [TestMethod]
        public void ItemsSoldTest()
        {
            Assert.AreEqual(6, service.GetItemsSold(sales));
        }
    }
}
