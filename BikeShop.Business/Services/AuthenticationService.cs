using BikeShop.Data.Repositories;
using BikeShop.Helpers;

namespace BikeShop.Business.Services
{
    public class AuthenticationService
    {
        public bool Login(string username, string password)
        {
            UserRepository repository = new UserRepository();

            var user = repository.GetUser(username);

            if (user == null)
                return false;

            return PasswordHelper.VerifyPassword(
                password,
                user.PasswordHash,
                user.PasswordSalt);
        }
    }
}