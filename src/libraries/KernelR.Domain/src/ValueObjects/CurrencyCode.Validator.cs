using System.Collections.Frozen;

namespace KernelR.Domain.ValueObjects;

internal static class CurrencyCodeValidator
{
    private static readonly FrozenSet<string> ValidCodes = new[]
    {
        "AED", "AFN", "ALL", "AMD", "ANG", "AOA", "ARS", "AUD", "AWG", "AZN",
        "BAM", "BBD", "BDT", "BGN", "BHD", "BIF", "BMD", "BND", "BOB", "BOV",
        "BRL", "BSD", "BTN", "BWP", "BYN", "BZD", "CAD", "CDF", "CHE", "CHF",
        "CHW", "CLF", "CLP", "CNY", "COP", "COU", "CRC", "CUC", "CUP", "CVE",
        "CZK", "DJF", "DKK", "DOP", "DZD", "EGP", "ERN", "ETB", "EUR", "FJD",
        "FKP", "GBP", "GEL", "GHS", "GIP", "GMD", "GNF", "GTQ", "GYD", "HKD",
        "HNL", "HRK", "HTG", "HUF", "IDR", "ILS", "INR", "IQD", "IRR", "ISK",
        "JMD", "JOD", "JPY", "KES", "KGS", "KHR", "KMF", "KPW", "KRW", "KWD",
        "KYD", "KZT", "LAK", "LBP", "LKR", "LRD", "LSL", "LYD", "MAD", "MDL",
        "MGA", "MKD", "MMK", "MNT", "MOP", "MRU", "MUR", "MVR", "MWK", "MXN",
        "MXV", "MYR", "MZN", "NAD", "NGN", "NIO", "NOK", "NPR", "NZD", "OMR",
        "PAB", "PEN", "PGK", "PHP", "PKR", "PLN", "PYG", "QAR", "RON", "RSD",
        "RUB", "RWF", "SAR", "SBD", "SCR", "SDG", "SEK", "SGD", "SHP", "SLE",
        "SOS", "SRD", "SSP", "STN", "SVC", "SYP", "SZL", "THB", "TJS", "TMT",
        "TND", "TOP", "TRY", "TTD", "TWD", "TZS", "UAH", "UGX", "USD", "USN",
        "UYI", "UYU", "UYW", "UZS", "VED", "VES", "VND", "VUV", "WST", "XAF",
        "XCD", "XOF", "XPF", "YER", "ZAR", "ZMW", "ZWL", "IRT"
    }.ToFrozenSet(StringComparer.Ordinal);

    internal static string NormalizeOrThrow(string value)
    {
        ArgumentNullException.ThrowIfNull(value, nameof(value));

        return TryNormalize(value.AsSpan(), out string normalizedValue)
            ? normalizedValue
            : throw new ArgumentException(
                "The value must be a valid three-letter currency code.",
                nameof(value));
    }

    internal static bool TryNormalize(ReadOnlySpan<char> value, out string normalizedValue)
    {
        normalizedValue = string.Empty;

        value = value.Trim();

        if (value.Length != 3)
            return false;

        Span<char> buffer = stackalloc char[3];

        for (int index = 0; index < value.Length; index++)
        {
            char character = value[index];

            switch (character)
            {
                case >= 'a' and <= 'z':
                    character = (char)(character - ('a' - 'A'));
                    break;

                case not (>= 'A' and <= 'Z'):
                    return false;

                default:
                    break;
            }

            buffer[index] = character;
        }

        string candidate = new(buffer);

        if (!ValidCodes.Contains(candidate))
            return false;

        normalizedValue = candidate;

        return true;
    }
}
