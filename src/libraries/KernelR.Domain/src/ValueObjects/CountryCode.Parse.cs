namespace KernelR.Domain.ValueObjects;

internal static class CountryCodeParse
{
    internal static CountryCode Parse(string s)
        => Parse(s, null);

    internal static CountryCode Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);

        return TryParse(s, provider, out CountryCode result)
            ? result
            : throw new FormatException("The input is not a valid ISO 3166-1 alpha-2 country code.");
    }

    internal static CountryCode Parse(ReadOnlySpan<char> s)
        => Parse(s, null);

    internal static CountryCode Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => TryParse(s, provider, out CountryCode result)
            ? result
            : throw new FormatException("The input is not a valid ISO 3166-1 alpha-2 country code.");

    internal static bool TryParse(string? s, out CountryCode result)
        => TryParse(s, null, out result);

    internal static bool TryParse(string? s, IFormatProvider? provider, out CountryCode result)
        => TryParse(s.AsSpan(), provider, out result);

    internal static bool TryParse(ReadOnlySpan<char> s, out CountryCode result)
        => TryParse(s, null, out result);

    internal static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out CountryCode result)
    {
        // Country codes are culture-independent; provider is intentionally ignored.
        ReadOnlySpan<char> value = s.Trim();

        if (value.Length != 2)
        {
            result = default;
            return false;
        }

        char first = ToUpperAscii(value[0]);
        char second = ToUpperAscii(value[1]);

        if (first == '\0' || second == '\0')
        {
            result = default;
            return false;
        }

        string normalizedValue = new([first, second]);

        if (!CountryCodeValidator.IsValid(normalizedValue))
        {
            result = default;
            return false;
        }

        result = CountryCode.CreateValidated(normalizedValue);
        return true;
    }

    internal static bool IsValid(string? value)
        => TryParse(value, null, out _);

    internal static bool IsValid(ReadOnlySpan<char> value)
        => TryParse(value, null, out _);

    private static char ToUpperAscii(char value)
        => value is >= 'a' and <= 'z'
            ? (char)(value - ('a' - 'A'))
            : value is >= 'A' and <= 'Z'
                ? value
                : '\0';
}
