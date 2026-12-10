using System;
using System.Security.Cryptography;

namespace StudentInformation.Data
{
    /// <summary>
    /// PBKDF2 password hashing. The stored value is a single string in the form
    /// iterations.saltBase64.hashBase64 so it can live in one database column.
    /// </summary>
    internal static class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            if (password == null)
            {
                password = string.Empty;
            }

            byte[] salt = new byte[SaltSize];

            using (RandomNumberGenerator generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(salt);
            }

            byte[] hash = Derive(password, salt, Iterations, HashSize);

            return Iterations + "." +
                Convert.ToBase64String(salt) + "." +
                Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string storedValue)
        {
            if (string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            string[] parts = storedValue.Split('.');

            if (parts.Length != 3)
            {
                return false;
            }

            int iterations;

            if (!int.TryParse(parts[0], out iterations) || iterations <= 0)
            {
                return false;
            }

            byte[] salt;
            byte[] expected;

            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expected = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (salt.Length == 0 || expected.Length == 0)
            {
                return false;
            }

            byte[] actual = Derive(password ?? string.Empty, salt, iterations, expected.Length);

            return FixedTimeEquals(actual, expected);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                return deriveBytes.GetBytes(length);
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length)
            {
                return false;
            }

            int difference = 0;

            for (int i = 0; i < left.Length; i++)
            {
                difference |= left[i] ^ right[i];
            }

            return difference == 0;
        }
    }
}
