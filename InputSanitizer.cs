using System;
using System.Net;
using System.Text.RegularExpressions;

namespace SafeVault;

public static class InputSanitizer
{
    public static string? SanitizeForSql(string? input)
    {
        if (input is null) return null;
        input = Regex.Replace(input, "[\x00-\x1F\x7F]", string.Empty);
        return input;
    }

    public static string? SanitizeForDisplay(string? input)
    {
        if (input is null) return null;
        var cleaned = SanitizeForSql(input);
        return WebUtility.HtmlEncode(cleaned);
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
