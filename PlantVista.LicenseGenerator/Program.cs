using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// =======================
// PlantVista License Generator
// =======================
Console.WriteLine("=== PlantVista License Generator ===\n");

Console.Write("Client Name: ");
string client = Console.ReadLine() ?? "";

Console.Write("Project Name: ");
string project = Console.ReadLine() ?? "";

Console.Write("Expiry Date (yyyy-MM-dd): ");
if (!DateTime.TryParse(Console.ReadLine(), out var expires))
{
    Console.WriteLine("❌ Invalid date format.");
    return;
}

// --------- LOAD OR GENERATE PRIVATE KEY ---------
const string privateKeyPath = "private_key.pem";
const string publicKeyPath = "public_key.pem";

RSA rsa;
if (File.Exists(privateKeyPath))
{
    rsa = RSA.Create();
    rsa.ImportFromPem(File.ReadAllText(privateKeyPath));
    Console.WriteLine("🔑 Loaded existing private key.");
}
else
{
    rsa = RSA.Create(2048);
    File.WriteAllText(privateKeyPath, rsa.ExportRSAPrivateKeyPem());
    File.WriteAllText(publicKeyPath, rsa.ExportRSAPublicKeyPem());
    Console.WriteLine("🆕 Generated new RSA key pair.");
}

// --------- CREATE LICENSE PAYLOAD ---------
var licenseData = new
{
    client,
    project,
    expires = expires.ToUniversalTime().ToString("O"),
    signature = "" // placeholder
};

string unsignedJson = JsonSerializer.Serialize(licenseData, new JsonSerializerOptions { WriteIndented = false });

// --------- SIGN THE PAYLOAD ---------
var dataBytes = Encoding.UTF8.GetBytes(unsignedJson);
var signature = rsa.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
string signatureBase64 = Convert.ToBase64String(signature);

// --------- FINAL LICENSE JSON ---------
var finalLicense = new
{
    client,
    project,
    expires = expires.ToUniversalTime().ToString("O"),
    signature = signatureBase64
};
string licenseJson = JsonSerializer.Serialize(finalLicense, new JsonSerializerOptions { WriteIndented = true });

// --------- OUTPUT ---------
var outputFile = $"{client.Replace(" ", "_")}_license.json";
File.WriteAllText(outputFile, licenseJson);

Console.WriteLine("\n✅ License generated successfully!");
Console.WriteLine($"📄 Saved to: {outputFile}");
Console.WriteLine("\n----- LICENSE CONTENT -----");
Console.WriteLine(licenseJson);
Console.WriteLine("\n🔐 Public Key (for API appsettings.json):\n");
Console.WriteLine(rsa.ExportRSAPublicKeyPem());
Console.WriteLine("\n----------------------------");
