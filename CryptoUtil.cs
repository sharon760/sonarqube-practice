using System.Security.Cryptography;
using System.Text;

namespace App
{
    public static class CryptoUtil
    {
        public static string HashMd5(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
 