using System;
using System.Security.Cryptography;
using System.Text;

namespace Sperry.MxS.QueryInsite.Server.Domain.Utilities
{
    /// <summary>
    /// Provides password encryption and decryption for secure storage
    /// </summary>
    public static class PasswordEncryption
    {
        private static readonly byte[] _entropy = Encoding.UTF8.GetBytes("MxS-INSITE-Server-2024");

        /// <summary>
        /// Encrypts a password for secure storage
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <returns>Encrypted password as Base64 string</returns>
        public static string Encrypt(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            try
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] encryptedBytes = ProtectedData.Protect(passwordBytes, _entropy, DataProtectionScope.LocalMachine);
                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"Password encryption failed: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Decrypts an encrypted password
        /// </summary>
        /// <param name="encryptedPassword">Encrypted password as Base64 string</param>
        /// <returns>Plain text password</returns>
        public static string Decrypt(string encryptedPassword)
        {
            if (string.IsNullOrEmpty(encryptedPassword))
                return string.Empty;

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedPassword);
                byte[] decryptedBytes = ProtectedData.Unprotect(encryptedBytes, _entropy, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"Password decryption failed: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
