namespace KernelR.Domain.ValueObjects;

internal static class NationalIdentifierParse
{
    internal static NationalIdentifier Parse(string s)
        => Parse(s, null);

    internal static NationalIdentifier Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);

        return TryParse(s, provider, out NationalIdentifier result)
            ? result
            : throw new FormatException("The input is not a valid national identifier.");
    }

    internal static NationalIdentifier Parse(ReadOnlySpan<char> s)
        => Parse(s, null);

    internal static NationalIdentifier Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => TryParse(s, provider, out NationalIdentifier result)
            ? result
            : throw new FormatException("The input is not a valid national identifier.");

    internal static bool TryParse(string? s, out NationalIdentifier result)
        => TryParse(s, null, out result);

    internal static bool TryParse(string? s, IFormatProvider? provider, out NationalIdentifier result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParse(s.AsSpan(), provider, out result);
    }

    internal static bool TryParse(ReadOnlySpan<char> s, out NationalIdentifier result)
        => TryParse(s, null, out result);

    internal static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NationalIdentifier result)
    {
        if (TryParse(s, out string normalizedValue, out CountryCode countryCode))
        {
            result = NationalIdentifier.CreateValidated(normalizedValue, countryCode);
            return true;
        }

        result = default;
        return false;
    }

    internal static bool TryParse(ReadOnlySpan<char> value, out string normalizedValue, out CountryCode countryCode)
    {
        normalizedValue = string.Empty;
        countryCode = default;

        if (value.Length < 4 || value[2] != ' ')
            return false;

        if (!CountryCode.TryParse(value[..2], null, out CountryCode parsedCountryCode))
            return false;

        ReadOnlySpan<char> identifier = value[3..];

        if (identifier.IsEmpty || char.IsWhiteSpace(identifier[0]))
            return false;

        if (!NationalIdentifierValidator.TryNormalize(identifier, parsedCountryCode.Value, out string parsedValue))
            return false;

        normalizedValue = parsedValue;
        countryCode = parsedCountryCode;

        return true;
    }

    internal static bool TryParse(
        ReadOnlySpan<char> value,
        CountryCode countryCode,
        out string normalizedValue)
    {
        normalizedValue = string.Empty;

        if (countryCode.IsDefault)
        {
            return false;
        }

        if (!NationalIdentifierValidator.TryNormalize(
            value,
            countryCode.Value,
            out string parsedValue))
        {
            return false;
        }

        normalizedValue = parsedValue;
        return true;
    }

    internal static bool IsValid(string? value)
        => TryParse(value, out _);

    internal static bool IsValid(ReadOnlySpan<char> value)
        => TryParse(value, out _);
}
