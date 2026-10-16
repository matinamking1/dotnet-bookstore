using System.Globalization;
using System.Security.Cryptography;

namespace Shop.Infrastructure.Security
{
    public sealed class Pbkdf2PasswordHasher : Common.Application.Security.IPasswordHasher
    {
        private const int Iterations = 600000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Algorithm = "PBKDF2-SHA256";

        public string Hash(string password)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(password);
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Algorithm}${Iterations.ToString(CultureInfo.InvariantCulture)}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public bool Verify(string storedHash, string password)
        {
            if (string.IsNullOrEmpty(storedHash) || storedHash.Length > 256 || password == null) return false;
            // Existing SHA256 hashes remain verifiable; rehash on successful login in the future host.
            if (!storedHash.StartsWith(Algorithm + "$", StringComparison.Ordinal))
                return storedHash.Length == 44 && Legacy.Sha256Hasher.IsCompare(storedHash, password);
            var parts = storedHash.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations)
                || iterations < 100000 || iterations > 2000000 || parts[2].Length > 88 || parts[3].Length > 88) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != SaltSize || expected.Length != HashSize) return false;
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(expected, actual);
            }
            catch (FormatException) { return false; }
        }
    }
}
