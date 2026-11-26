using System.Security.Cryptography.X509Certificates;

namespace SDS.SurveyQC.DataProvider.Domain.Helpers;

/// <summary>
/// Helper class for loading X.509 certificates from PEM files
/// </summary>
public static class CertificateLoader
{
    /// <summary>
    /// Load certificate from PEM files
    /// </summary>
    /// <param name="certPath">Path to certificate file</param>
    /// <param name="keyPath">Path to private key file</param>
    /// <returns>X509Certificate2 with private key</returns>
    public static X509Certificate2? LoadFromPemFiles(string? certPath, string? keyPath)
    {
        if (string.IsNullOrWhiteSpace(certPath) || string.IsNullOrWhiteSpace(keyPath))
            return null;

        if (!File.Exists(certPath))
            throw new FileNotFoundException($"Certificate file not found: {certPath}");

        if (!File.Exists(keyPath))
            throw new FileNotFoundException($"Private key file not found: {keyPath}");

        var certPem = File.ReadAllText(certPath);
        var keyPem = File.ReadAllText(keyPath);

        return X509Certificate2.CreateFromPem(certPem, keyPem);
    }
}
