using System;
using System.Security.Cryptography;

namespace CarRentalApp
{
    /// <summary>
    /// Şifreleri PBKDF2 ile saklar ve doğrular.
    /// Biçim: PBKDF2-SHA512$tur sayısı$tuz$özet
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2-SHA512$";
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            var hash = Derive(password, salt, Iterations, HashSize);
            return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// Girilen şifreyi doğrular. Hash'e geçilmeden önce kaydedilmiş düz metin şifreleri de kabul eder;
        /// çağıran taraf bunları <see cref="IsHashed"/> ile bulup hash'leyerek güncellemelidir.
        /// </summary>
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;
            if (!IsHashed(stored)) return string.Equals(password, stored, StringComparison.Ordinal);

            var parts = stored.Split('$');
            int iterations;
            if (parts.Length != 4 || !int.TryParse(parts[1], out iterations) || iterations < 1) return false;

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                return expected.Length == HashSize &&
                       FixedTimeEquals(Derive(password, salt, iterations, HashSize), expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int size)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA512))
            {
                return kdf.GetBytes(size);
            }
        }

        // Karşılaştırma süresi, kaç baytın eşleştiğini ele vermesin
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
