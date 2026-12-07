using Microsoft.VisualStudio.TestTools.UnitTesting;
using BikeShop.Helpers;
using BikeShop.Models;

namespace BikeShopTests
{
    [TestClass]
    public sealed class PasswordTests
    {
        [TestMethod]
        public void CorrectPasswordTest()
        {
            string password = "Test123!";
            var result = PasswordHelper.HashPassword(password);

            bool verified = PasswordHelper.VerifyPassword(
                password, result.Hash, result.Salt);

            Assert.IsTrue(verified);
        }

        [TestMethod]
        public void IncorrectPasswordTest()
        {
            string password = "Test123!";
            var result = PasswordHelper.HashPassword(password);

            bool verified = PasswordHelper.VerifyPassword(
                "WrongPassword!", result.Hash, result.Salt);

            Assert.IsFalse(verified);
        }

        [TestMethod]
        public void UniqueSaltTest()
        {
            string password = "Test123!";

            var result1 = PasswordHelper.HashPassword(password);
            var result2 = PasswordHelper.HashPassword(password);

            Assert.AreNotEqual(result1.Salt, result2.Salt);
            Assert.AreNotEqual(result1.Hash, result2.Hash);
        }
    }
}
