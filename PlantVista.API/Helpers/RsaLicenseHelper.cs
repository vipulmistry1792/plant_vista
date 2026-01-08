using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PlantVista.API.Helpers
{
    public static class RsaLicenseHelper
    {
        public static bool VerifyLicense(string publicKeyPem, string licenseJson)
        {
            try
            {
                var doc = JsonDocument.Parse(licenseJson);
                if (!doc.RootElement.TryGetProperty("signature", out var sigProp))
                    return false;

                string signature = sigProp.GetString() ?? "";
                string unsignedPayload = licenseJson.Replace($"\"signature\":\"{signature}\"", "\"signature\":\"\"");

                using var rsa = RSA.Create();
                rsa.ImportFromPem(publicKeyPem);

                var data = Encoding.UTF8.GetBytes(unsignedPayload);
                var sigBytes = Convert.FromBase64String(signature);

                return rsa.VerifyData(data, sigBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsExpired(string licenseJson)
        {
            var doc = JsonDocument.Parse(licenseJson);
            var expires = doc.RootElement.GetProperty("expires").GetDateTime();
            return DateTime.UtcNow > expires;
        }

        public static string? GetClient(string licenseJson)
        {
            var doc = JsonDocument.Parse(licenseJson);
            return doc.RootElement.TryGetProperty("client", out var val) ? val.GetString() : null;
        }
    }
}
