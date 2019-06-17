using CryptoHelper;

namespace Clinic.Core
{
    public static class Extensions
    {
        public static string HashPassword(this string password) => Crypto.HashPassword(password);

        public static bool VerifyHashedPassword(this string hashedPassword, string password) => Crypto.VerifyHashedPassword(hashedPassword, password);
    }
}
