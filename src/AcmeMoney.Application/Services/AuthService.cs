using System.Security.Cryptography;
using AcmeMoney.Application.Interfaces;

namespace AcmeMoney.Application.Services;

public class AuthService
{
    private const int SaltSize = 16; // 128 bits
    private const int HashSize = 32; // 256 bits
    private const int Iterations = 600_000; //owasp recommendation

    public static string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize
        );

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool CheckPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
            return false;

        var partes = hash.Split('.');
        if (partes.Length != 2)
            return false;

        byte[] salt;
        byte[] hashOriginal;

        try
        {
            salt = Convert.FromBase64String(partes[0]);
            hashOriginal = Convert.FromBase64String(partes[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        var hashTentativa = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            hashOriginal.Length
        );

        return CryptographicOperations.FixedTimeEquals(hashOriginal, hashTentativa);
    }
}
