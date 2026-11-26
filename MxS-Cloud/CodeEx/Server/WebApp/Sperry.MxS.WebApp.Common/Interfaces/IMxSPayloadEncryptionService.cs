namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSPayloadEncryptionService
    {
        bool IsEnabled { get; }

        /// <summary>
        /// Base64 SPKI public key for the browser, or null when encryption is not configured.
        /// </summary>
        string GetPublicKey();

        /// <summary>
        /// Decrypts values carrying the encrypted marker and returns anything else untouched,
        /// so clients that predate this feature keep working.
        /// </summary>
        string DecryptIfEncrypted(string value);
    }
}
