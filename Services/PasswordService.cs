using System.Security.Cryptography;
using System.Text;

namespace AutoServiceApi.Services;

public class PasswordService
{
    // Vienkāršs hash (mācību projektam OK). Ja gribi labāk — BCrypt.Net-Next pakotni.
    public string Hash(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public bool Verify(string password, string passwordHash) => Hash(password) == passwordHash;
}
