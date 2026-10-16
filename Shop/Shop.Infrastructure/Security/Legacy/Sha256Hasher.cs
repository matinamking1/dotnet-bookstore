using System.Security.Cryptography;
using System.Text;

namespace Shop.Infrastructure.Security.Legacy;

internal static class Sha256Hasher
{
    public static string Hash(string inputValue)
    {
        using var sha256 = SHA256.Create();
        var originalBytes = Encoding.UTF8.GetBytes(inputValue);
        var encodedBytes = sha256.ComputeHash(originalBytes);
        return Convert.ToBase64String(encodedBytes);
    }

    public static bool IsCompare(string hashText, string rawText)
    {
        var hash = Hash(rawText);
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(hashText), Encoding.UTF8.GetBytes(hash));
    }
}