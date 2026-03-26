using System.Security.Cryptography;
using System.Text;

namespace ProjectFaintzBackend.Helpers
{
    public static class AccountGenerator
    {
        private const string EmailChars = "abcdefghijklmnopqrstuvwxyz0123456789";
        private const string PasswordChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%";
        private const string UsernameChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-";

        public static string GenerateRandomEmail(string domain = "faintz.com", int length = 10)
        {
            return $"{GenerateRandomString(length, EmailChars)}@{domain}";
        }

        public static string GenerateRandomPassword(int length = 12)
        {
            return GenerateRandomString(length, PasswordChars);
        }

        public static string SanitizeUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return string.Empty;

            var sb = new StringBuilder();

            foreach (char c in username.Trim())
            {
                if (UsernameChars.Contains(c))
                    sb.Append(c);
            }

            return sb.ToString();
        }

        private static string GenerateRandomString(int length, string chars)
        {
            var bytes = new byte[length];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);

            var sb = new StringBuilder(length);

            foreach (var b in bytes)
            {
                sb.Append(chars[b % chars.Length]);
            }

            return sb.ToString();
        }
    }
}