- Per the proffessors feedback this new branch was created to adapt this projects
into a seperated layer architecture.
- The Bikeshop project is the presentation layer.
- It is responsible for the user interface, handling user input and displaying information and communicating
with the business layer.
- The BikeShop.Business project is the business layer.
- It's responsible for performing calculatings, validating data, enforcing rules and
coordinating operations between the presentation and data layers.
- The BikeShop.Data project is the data layer.
- It's responsible with communicating with the database through EF. It can retreive, insert, update and delete.
- This project also contains the entities from the old version, and a repositories folder.
- Below is the login code before it was adapted to the new architecture.
- Notice how it communicates with the databasse directly, and how it handles the password hashing and verification.
```csharp
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var user = db.Users.FirstOrDefault(u => u.Username == username);

                if (user == null || !PasswordHelper.VerifyPassword(
                    password, user.PasswordHash, user.PasswordSalt))
                {
                    MessageBox.Show(this, "Invalid username or password.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
                return;
            }
```
- This is the login code in the display layer after it was adapted.
```csharp
try
{
    AuthenticationService auth = new AuthenticationService();

    if (!auth.Login(username, password))
    {
        MessageBox.Show(this, "Invalid username or password.");
        return;
    }
}
catch (Exception ex)
{
    ErrorLogger.Log(ex);
    MessageBox.Show(ex.GetBaseException().Message);
    return;
}
```
- this is the login code in the business layer. It requests the user record from the data layer and 
handles the password hashing and verification.
```csharp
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
```
- Finally, this is the code in the data lyer. It retrieves the user record from there.
using BikeShop.Entities;
using BikeShop.Helpers;
```csharp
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
```