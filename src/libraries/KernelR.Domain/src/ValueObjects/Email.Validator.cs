using System.Text.RegularExpressions;

namespace KernelR.Domain.ValueObjects;

internal static partial class EmailValidator
{
    internal const int MaxLength = 254;
    internal const int MaxLocalPartLength = 64;

    [GeneratedRegex(
        @"\A[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
        @"@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z]{2,}\z",
        RegexOptions.CultureInvariant)]
    private static partial Regex AllowedPattern();

    internal static bool IsValid(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength)
        {
            return false;
        }

        int atIndex = value.IndexOf('@');

        if (atIndex <= 0 || atIndex > MaxLocalPartLength)
        {
            return false;
        }

        return AllowedPattern().IsMatch(value);
    }
}
