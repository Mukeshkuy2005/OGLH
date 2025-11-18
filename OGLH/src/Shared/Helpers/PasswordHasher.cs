using System;
using System.Security.Cryptography;

namespace OGLH.Shared.Helpers
{
    public static class PasswordHasher
    {
        // PBKDF2 parameters
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 32;  // 256 bit
        private const int Iterations = 100_000;

        public static (string Hash, string Salt) Hash(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var saltBytes = new byte[SaltSize];
            rng.GetBytes(saltBytes);
            var salt = Convert.ToBase64String(saltBytes);

            using var derive = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
            var key = Convert.ToBase64String(derive.GetBytes(KeySize));
            return (key, salt);
        }

        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            var saltBytes = Convert.FromBase64String(storedSalt);
            using var derive = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
            var attemptedKey = Convert.ToBase64String(derive.GetBytes(KeySize));
            return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(attemptedKey), Convert.FromBase64String(storedHash));
        }
    }
}
