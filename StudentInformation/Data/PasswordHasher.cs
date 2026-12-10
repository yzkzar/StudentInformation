using System;
using System.Security.Cryptography;

namespace StudentInformation.Data
{
    /// <summary>
    /// PBKDF2 password hashing. New values use SHA-256 and are stored as
    /// v2.iterations.saltBase64.hashBase64. Legacy three-part values
    /// (iterations.saltBase64.hashBase64) were produced with the SHA-1 default
    /// and are still accepted so existing accounts keep working.
    /// </summary>
    internal static class PasswordHasher
    {
        private const string VersionPrefix = "v2";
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

            byte[] hash = Derive(password, salt, Iterations, HashSize, HashAlgorithmName.SHA256);

            return VersionPrefix + "." +
                Iterations + "." +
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

            int iterations;
            byte[] salt;
            byte[] expected;
            HashAlgorithmName algorithm;

            if (parts.Length == 4)
            {
                if (!string.Equals(parts[0], VersionPrefix, StringComparison.Ordinal))
                {
                    return false;
                }

                if (!TryParseIterations(parts[1], out iterations) ||
                    !TryDecode(parts[2], out salt) ||
                    !TryDecode(parts[3], out expected))
                {
                    return false;
                }

                algorithm = HashAlgorithmName.SHA256;
            }
            else if (parts.Length == 3)
            {
                if (!TryParseIterations(parts[0], out iterations) ||
                    !TryDecode(parts[1], out salt) ||
                    !TryDecode(parts[2], out expected))
                {
                    return false;
                }

                algorithm = HashAlgorithmName.SHA1;
            }
            else
            {
                return false;
            }

            if (salt.Length == 0 || expected.Length == 0)
            {
                return false;
            }

            byte[] actual = Derive(password ?? string.Empty, salt, iterations, expected.Length, algorithm);

            return FixedTimeEquals(actual, expected);
        }

        private static bool TryParseIterations(string value, out int iterations)
        {
            iterations = 0;

            return int.TryParse(value, out iterations) && iterations > 0;
        }

        private static bool TryDecode(string value, out byte[] bytes)
        {
            bytes = null;

            try
            {
                bytes = Convert.FromBase64String(value);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derive(
            string password,
            byte[] salt,
            int iterations,
            int length,
            HashAlgorithmName algorithm)
        {
            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations, algorithm))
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
