using System.Security.Cryptography;
using System.Text;

namespace Shop.Infrastructure.Security.Legacy;

public static class PasswordHelper
{
    [Obsolete("Legacy only. Use IPasswordHasher for passwords; do not create new MD5 hashes.")]
    public static string EncodePasswordMd5(string pass) //Encrypt using MD5   
    {
        using MD5 md5 = MD5.Create();
        byte[] inputBytes = Encoding.ASCII.GetBytes(pass);
        byte[] hashBytes = md5.ComputeHash(inputBytes);

        // Convert the byte array to hexadecimal string
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < hashBytes.Length; i++)
        {
            sb.Append(hashBytes[i].ToString("X2"));
        }

        return sb.ToString();
    }
}