using System.Security.Cryptography;
using System.Text;
using DenTracking.Business.Contracts;
using Microsoft.Extensions.Configuration;

namespace DenTracking.Business.Services;

public class CryptoService : ICryptoService
{
    private readonly string _keyPhrase;

    public CryptoService(IConfiguration configuration)
    {
        _keyPhrase = configuration["Security:EncryptionKey"] ?? throw new InvalidOperationException("Security:EncryptionKey is required.");
    }

    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        const int iterations = 120_000;
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[1]);
        var expectedHash = Convert.FromBase64String(parts[2]);
        var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    public string Encrypt(string plaintext)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var keyMaterial = Rfc2898DeriveBytes.Pbkdf2(_keyPhrase, salt, 100_000, HashAlgorithmName.SHA256, 64);
        var aesKey = keyMaterial[..32];
        var hmacKey = keyMaterial[32..];
        var iv = RandomNumberGenerator.GetBytes(16);

        using var aes = Aes.Create();
        aes.Key = aesKey;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plaintext);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        var payload = Combine(salt, iv, cipherBytes);
        using var hmac = new HMACSHA256(hmacKey);
        var signature = hmac.ComputeHash(payload);

        return string.Join('.', Convert.ToBase64String(salt), Convert.ToBase64String(iv), Convert.ToBase64String(cipherBytes), Convert.ToBase64String(signature));
    }

    public string Decrypt(string encryptedValue)
    {
        var parts = encryptedValue.Split('.');
        if (parts.Length != 4)
        {
            throw new CryptographicException("Invalid encrypted payload.");
        }

        var salt = Convert.FromBase64String(parts[0]);
        var iv = Convert.FromBase64String(parts[1]);
        var cipherBytes = Convert.FromBase64String(parts[2]);
        var signature = Convert.FromBase64String(parts[3]);

        var keyMaterial = Rfc2898DeriveBytes.Pbkdf2(_keyPhrase, salt, 100_000, HashAlgorithmName.SHA256, 64);
        var aesKey = keyMaterial[..32];
        var hmacKey = keyMaterial[32..];

        var payload = Combine(salt, iv, cipherBytes);
        using var hmac = new HMACSHA256(hmacKey);
        var expectedSig = hmac.ComputeHash(payload);

        if (!CryptographicOperations.FixedTimeEquals(signature, expectedSig))
        {
            throw new CryptographicException("Invalid signature.");
        }

        using var aes = Aes.Create();
        aes.Key = aesKey;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static byte[] Combine(params byte[][] arrays)
    {
        var length = arrays.Sum(x => x.Length);
        var result = new byte[length];
        var offset = 0;

        foreach (var array in arrays)
        {
            Buffer.BlockCopy(array, 0, result, offset, array.Length);
            offset += array.Length;
        }

        return result;
    }
}

