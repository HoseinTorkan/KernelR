using KernelR.Domain.ValueObjects.Abstraction;

namespace KernelR.Domain.ValueObjects;

internal static class EmailFormat
{
    private const char PersianZero = '\u06F0';
    private const char ArabicIndicZero = '\u0660';

    internal static string Format(string value)
        => Format(value, null);

    internal static string Format(string value, string? format)
    {
        string normalizedFormat = NormalizeFormat(format);

        if (value.Length == 0)
        {
            if (normalizedFormat is "G" or "P" or "A" or "L" or "LG" or "LP" or "LA" or "D" or "DG" or "DP" or "DA")
            {
                return string.Empty;
            }

            throw new FormatException("The value is not a valid email address.");
        }

        int atIndex = StringOperations.IndexOf(value, '@');

        string localPart = StringOperations.Substring(value, 0, atIndex);
        string domain = StringOperations.Substring(value, atIndex + 1);

        return normalizedFormat switch
        {
            "G" => value,
            "P" => ConvertDigits(value, PersianZero),
            "A" => ConvertDigits(value, ArabicIndicZero),

            "L" or "LG" => localPart,
            "LP" => ConvertDigits(localPart, PersianZero),
            "LA" => ConvertDigits(localPart, ArabicIndicZero),

            "D" or "DG" => domain,
            "DP" => ConvertDigits(domain, PersianZero),
            "DA" => ConvertDigits(domain, ArabicIndicZero),

            _ => throw new FormatException("The value is not a valid email address.")
        };
    }

    internal static bool TryFormat(
        string value,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format)
    {
        string formattedValue = Format(value, format.ToString());

        if (!StringOperations.AsSpan(formattedValue).TryCopyTo(destination))
        {
            charsWritten = 0;
            return false;
        }

        charsWritten = formattedValue.Length;
        return true;
    }

    private static string NormalizeFormat(string? format)
        => string.IsNullOrEmpty(format)
        ? "G"
        : StringOperations.ToUpperInvariant(format);

    private static string ConvertDigits(string value, char zero)
    {
        char[] characters = StringOperations.ToCharArray(value);

        for (int index = 0; index < characters.Length; index++)
        {
            if (characters[index] is >= '0' and <= '9')
            {
                characters[index] = (char)(zero + characters[index] - '0');
            }
        }

        return new string(characters);
    }
}
