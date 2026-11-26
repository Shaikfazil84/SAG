namespace Sperry.MxS.Core.Common.Models.Configurations
{
    /// <summary>
    /// RSA key used to decrypt sensitive fields that the browser encrypts before sending.
    /// When no private key is configured the feature stays off and clients send values unchanged.
    /// </summary>
    public class PayloadEncryptionOptions
    {
        /// <summary>
        /// PKCS#8 private key, either PEM or plain base64 so it can be supplied as a single-line secret.
        /// </summary>
        public string PrivateKey { get; set; }
    }
}
