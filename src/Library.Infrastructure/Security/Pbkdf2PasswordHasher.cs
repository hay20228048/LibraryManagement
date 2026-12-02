using System.Security.Cryptography;
using Library.Application.Users;

namespace Library.Infrastructure.Security;

public sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int Iterations = 600_000;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, 32);

        return $"pbkdf2-sha256:{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }


    public bool Verify(string password, string storedHash)
{
    var parts = storedHash.Split(':');

    if (parts.Length != 4 ||
        parts[0] != "pbkdf2-sha256" ||
        !int.TryParse(parts[1], out var iterations) ||
        iterations is < 600_000 or > 2_000_000)
    {
        return false;
    }

    Span<byte> salt = stackalloc byte[16];
    Span<byte> expected = stackalloc byte[32];

    if (!Convert.TryFromBase64String(parts[2], salt, out var saltLength) ||
        saltLength != salt.Length ||
        !Convert.TryFromBase64String(parts[3], expected, out var hashLength) ||
        hashLength != expected.Length)
    {
        return false;
    }

    var actual = Rfc2898DeriveBytes.Pbkdf2(
        password.AsSpan(), salt, iterations, HashAlgorithmName.SHA256, expected.Length);

    return CryptographicOperations.FixedTimeEquals(actual, expected);
}
}