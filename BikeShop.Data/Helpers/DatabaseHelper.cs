using BikeShop.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace BikeShop.Helpers
{
    public static class DatabaseHelper
    {
        public static BikeStoreContext CreateContext()
        {
            string databasePath = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "BikeShop.Data",
                "Database",
                "BikeStore.mdf"));

            string connectionString =
                $@"Data Source=(LocalDB)\MSSQLLocalDB;
                AttachDbFilename=""{databasePath}"";
                Integrated Security=True;
                Connect Timeout=30;";

            var options = new DbContextOptionsBuilder<BikeStoreContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new BikeStoreContext(options);
        }
    }
}