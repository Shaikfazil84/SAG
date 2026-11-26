using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSPayloadEncryptionService : IMxSPayloadEncryptionService
    {
        // Marks a value the browser has encrypted. The version allows the key to be rotated later.
        private const string EncryptedPrefix = "enc:v1:";

        private readonly RSA _rsa;
        private readonly string _publicKey;
        private readonly ILogger _logger;

        public MxSPayloadEncryptionService(IOptions<PayloadEncryptionOptions> options, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<MxSPayloadEncryptionService>();

            string privateKey = options?.Value?.PrivateKey;
            if (string.IsNullOrWhiteSpace(privateKey))
            {
                return;
            }

            try
            {
                RSA rsa = RSA.Create();
                if (privateKey.Contains("-----BEGIN"))
                {
                    rsa.ImportFromPem(privateKey);
                }
                else
                {
                    rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey.Trim()), out _);
                }
                _rsa = rsa;
                _publicKey = Convert.ToBase64String(rsa.ExportSubjectPublicKeyInfo());
                _logger.LogInformation("Payload encryption is enabled.");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Payload encryption key could not be loaded. Sensitive fields will not be encrypted.");
            }
        }

        public bool IsEnabled => _rsa != null;

        public string GetPublicKey() => _publicKey;

        public string DecryptIfEncrypted(string value)
        {
            if (string.IsNullOrEmpty(value) || !value.StartsWith(EncryptedPrefix, StringComparison.Ordinal))
            {
                return value;
            }

            if (_rsa == null)
            {
                throw new InvalidOperationException("An encrypted value was received but no decryption key is configured on this server.");
            }

            byte[] cipher = Convert.FromBase64String(value.Substring(EncryptedPrefix.Length));
            byte[] plain = _rsa.Decrypt(cipher, RSAEncryptionPadding.OaepSHA256);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
