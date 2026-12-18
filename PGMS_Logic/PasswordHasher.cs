using System.Security.Cryptography;

namespace PGMS_Logic
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;        // matches VARBINARY(16)
        private const int HashSize = 32;        // matches VARBINARY(32)
        private const int Iterations = 100_000; // demo value; see note below

        // Used at registration: makes a new random salt and hashes with it.
        public static (byte[] Hash, byte[] Salt) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return (hash, salt);
        }

        // Used at login: re-hashes the typed password with the stored salt and compares.
        public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
        {
            byte[] attempt = Rfc2898DeriveBytes.Pbkdf2(
                password, storedSalt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return CryptographicOperations.FixedTimeEquals(attempt, storedHash);
        }
    }
}