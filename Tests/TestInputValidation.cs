using NUnit.Framework;
using SafeVault;

namespace SafeVault.Tests;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void TestForSQLInjection()
    {
        var repo = new UserRepository();
        var malicious = "'; DROP TABLE Users;--";
        var cmd = repo.GetUserByUsernameCommand(malicious);
        Assert.That(cmd.CommandText, Does.Contain("@username"));
        Assert.That(cmd.Parameters["@username"].Value, Is.EqualTo(malicious));
    }

    [Test]
    public void TestForXSS()
    {
        var raw = "<script>alert('xss')</script>";
        var clean = InputSanitizer.SanitizeForDisplay(raw);
        Assert.False(clean?.Contains("<script>", System.StringComparison.OrdinalIgnoreCase));
        Assert.That(clean, Does.Contain("&lt;script&gt;"));
    }

    [Test]
    public void TestEmailValidation()
    {
        Assert.IsTrue(InputSanitizer.IsValidEmail("user@example.com"));
        Assert.IsFalse(InputSanitizer.IsValidEmail("bad@@example"));
    }

    [Test]
    public void TestPasswordHashingAndVerification()
    {
        var auth = new AuthService();
        var pw = "P@ssw0rd!";
        var hash = auth.HashPassword(pw);
        Assert.IsTrue(auth.VerifyPassword(pw, hash));
        Assert.IsFalse(auth.VerifyPassword("wrong", hash));
    }

    [Test]
    public void TestRoleAuthorization()
    {
        var auth = new AuthService();
        Assert.IsTrue(auth.AuthorizeRole("admin", "Admin"));
        Assert.IsFalse(auth.AuthorizeRole("admin", "user"));
    }
}
