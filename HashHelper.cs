using System.Security.Cryptography;
using System.Text;
namespace AudioPlayerV2
{
    public static class HashHelper
    {
        public static string Sha256(string input)
            => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(input)));
        public static bool Verify(string input, string hash) => Sha256(input) == hash;
    }
}
