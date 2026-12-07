using BikeShop.Business.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public class ErrorServiceTests
    {
        private readonly ErrorService service = new ErrorService();

        [TestMethod]
        public void ValidDateRangeTest()
        {
            DateTime start = new DateTime(2026, 12, 1);
            DateTime end = new DateTime(2026, 12, 6);

            Assert.IsTrue(service.IsValidDateRange(start, end));
        }

        [TestMethod]
        public void InvalidDateRangeTest()
        {
            DateTime start = new DateTime(2026, 12, 6);
            DateTime end = new DateTime(2026, 12, 1);

            Assert.IsFalse(service.IsValidDateRange(start, end));
        }

        [TestMethod]
        public void SameMinuteDateRangeTest()
        {
            DateTime start = new DateTime(2026, 12, 6, 10, 30, 45);
            DateTime end = new DateTime(2026, 12, 6, 10, 30, 15);

            Assert.IsTrue(service.IsValidDateRange(start, end));
        }
    }
}
