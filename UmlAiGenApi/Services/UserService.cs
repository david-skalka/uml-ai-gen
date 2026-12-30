using System.Security.Cryptography;
using System.Text;
using UmlAiGenApi.Models;
using UmlAiGenApi.Options;
using Microsoft.Extensions.Options;

namespace UmlAiGenApi.Services;

public class UserService(ApplicationDbContext db, IOptions<UserSettings> userSettings)
{
    public User? Validate(string login, string password)
    {
        var user = db.Users
            .AsEnumerable()
            .SingleOrDefault(x => string.Equals(x.Login, login, StringComparison.OrdinalIgnoreCase));
        if (user is null)
            return null;

        var hashed = Hash(password, userSettings.Value.Salt);
        if (user.Password != hashed)
            return null;

        return new User
        {
            Id = user.Id,
            Login = user.Login,
            Role = user.Role,
            Password = ""
        };
    }

    public void ChangePassword(int id, string password)
    {
        db.Users.Single(x => x.Id == id).Password = Hash(password, userSettings.Value.Salt);
        db.SaveChanges();
    }

    public static string Hash(string input, string salt)
    {
        var hashBytes = SHA1.HashData(Encoding.UTF8.GetBytes($"{input}{salt}"));
        return Convert.ToHexStringLower(hashBytes);
    }
}