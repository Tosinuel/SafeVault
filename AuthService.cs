using System;

namespace SafeVault;

public class AuthService
{
    public string HashPassword(string password)
    {
        if (password is null) throw new ArgumentNullException(nameof(password));
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        if (password is null) throw new ArgumentNullException(nameof(password));
        if (hash is null) throw new ArgumentNullException(nameof(hash));
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    public bool AuthorizeRole(string requiredRole, string? userRole)
    {
        if (requiredRole is null) throw new ArgumentNullException(nameof(requiredRole));
        return string.Equals(requiredRole, userRole ?? string.Empty, StringComparison.OrdinalIgnoreCase);
    }
}
