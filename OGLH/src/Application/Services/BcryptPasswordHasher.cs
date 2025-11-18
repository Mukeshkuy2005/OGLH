using BCrypt.Net;
using System.Security.Cryptography;

namespace OGLH.Application.Services;

public class BcryptPasswordHasher : IPasswordHasher
{
    public PasswordHashResult Hash(string plain)
    {
        var salt = GenerateSalt();
        var hash = BCrypt.Net.BCrypt.HashPassword(plain + salt);
        return new PasswordHashResult(hash, salt);
    }

    public bool Verify(string plain, string hash, string salt)
    {
        return BCrypt.Net.BCrypt.Verify(plain + salt, hash);
    }

    private string GenerateSalt(int size = 16)
    {
        var salt = new byte[size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        return Convert.ToBase64String(salt);
    }
}