using System;
using System.Security.Cryptography;

namespace DentalClinicPro
{
    /// <summary>
    /// Хешування паролів за стандартом PBKDF2 (SHA-256) із випадковою сіллю.
    /// Формат збереження в базі: "ітерації:сіль_Base64:хеш_Base64".
    /// </summary>
    public static class PasswordHelper
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;   // 128 біт
        private const int HashSize = 32;   // 256 біт

        // Створює хеш для нового пароля
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = GetHash(password, salt, Iterations);
            return Iterations + ":" + Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        // Перевіряє введений пароль зі збереженим хешем
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 3)
                return false;

            int iterations;
            if (!int.TryParse(parts[0], out iterations))
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expected = Convert.FromBase64String(parts[2]);
                byte[] actual = GetHash(password, salt, iterations);
                return SlowEquals(expected, actual);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] GetHash(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        // Порівняння за сталий час (захист від атак за часом виконання)
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
