using System.Security.Cryptography;
using System.Text;

namespace API.Services;

public interface IPasswordService
{
    string HashPassword(string password, out string salt);
    bool VerifyPassword(string password, string hash, string salt);
}

public class PasswordService : IPasswordService
{
    public string HashPassword(string password, out string salt)
    {
        // Generate a random salt
        using var rng = RandomNumberGenerator.Create();
        var saltBytes = new byte[32];
        rng.GetBytes(saltBytes);
        salt = Convert.ToBase64String(saltBytes);

        // Hash the password with the salt
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);

        return Convert.ToBase64String(hash);
    }

    public bool VerifyPassword(string password, string hash, string salt)
    {
        try
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
            var testHash = pbkdf2.GetBytes(32);
            var hashBytes = Convert.FromBase64String(hash);

            return CryptographicOperations.FixedTimeEquals(testHash, hashBytes);
        }
        catch
        {
            return false;
        }
    }
}