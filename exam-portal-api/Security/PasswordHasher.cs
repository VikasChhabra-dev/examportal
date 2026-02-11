using System.Security.Cryptography;
using System.Text;

namespace ExamPortal.Api.Security;

public class PasswordHasher
{
    public string Hash(string password)
    {
        // Demo only. In production use ASP.NET Identity.
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public bool Verify(string password, string hash)
        => Hash(password) == hash;
}
