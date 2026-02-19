using System.Security.Cryptography;
namespace SalesApi.Services
{

    public static class PasswordHelper
    {
        private const int SaltSize = 16;       // 128 bits
        private const int KeySize = 32;        // 256 bits  
        private const int Iterations = 100_000;

        public static (byte[] Hash, byte[] Salt) HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(KeySize);

            return (hash, salt);
        }

        public static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, storedSalt, Iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(KeySize);

            return CryptographicOperations.FixedTimeEquals(hash, storedHash);
        }
    }

}
