using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

internal static class CurrencyCodeParse
{
    internal static CurrencyCode Parse(string value, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryParse(value.AsSpan(), provider, out CurrencyCode result)
            ? result
            : throw new FormatException("The input string is not a valid currency code.");
    }

    internal static CurrencyCode Parse(ReadOnlySpan<char> value, IFormatProvider? provider)
        => TryParse(value, provider, out CurrencyCode result)
            ? result
            : throw new FormatException("The input string is not a valid currency code.");

    internal static bool TryParse([NotNullWhen(true)] string? value, IFormatProvider? provider, out CurrencyCode result)
    {
        switch (value)
        {
            case null:
                result = default;
                return false;

            default:
                return TryParse(value.AsSpan(), provider, out result);
        }
    }

    internal static bool TryParse(ReadOnlySpan<char> value, IFormatProvider? provider, out CurrencyCode result)
    {
        if (!CurrencyCodeValidator.TryNormalize(value, out string normalizedValue))
        {
            result = default;
            return false;
        }

        result = CurrencyCode.CreateValidated(normalizedValue);

        return true;
    }
}
