using BikeShop.Entities;
using BikeShop.Helpers;

namespace BikeShop.Data.Repositories
{
    public class UserRepository
    {
        public User? GetUser(string username)
        {
            using var db = DatabaseHelper.CreateContext();

            return db.Users.FirstOrDefault(u => u.Username == username);
        }
    }
}