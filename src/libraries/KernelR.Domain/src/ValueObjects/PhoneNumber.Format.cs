
using KernelR.Domain.ValueObjects.Abstraction;

namespace KernelR.Domain.ValueObjects;

internal static class PhoneNumberFormat
{
    private const string IranCallingCode = "98";
    private const string AfghanistanCallingCode = "93";

    private const char PersianZero = '\u06F0';
    private const char ArabicIndicZero = '\u0660';

    internal static string Format(string value)
        => Format(value, null);

    internal static string Format(string value, string? format)
    {
        string normalizedFormat = string.IsNullOrEmpty(format)
            ? "G"
            : StringOperations.ToUpperInvariant(format);

        return normalizedFormat switch
        {
            "G" => value,
            "P" => ConvertDigits(value, PersianZero),
            "A" => ConvertDigits(value, ArabicIndicZero),

            "SG" => ConvertDigits(FormatGrouped(value, ' '), '0'),
            "SP" => ConvertDigits(FormatGrouped(value, ' '), PersianZero),
            "SA" => ConvertDigits(FormatGrouped(value, ' '), ArabicIndicZero),

            "DG" => FormatGrouped(value, '-'),
            "DP" => ConvertDigits(FormatGrouped(value, '-'), PersianZero),
            "DA" => ConvertDigits(FormatGrouped(value, '-'), ArabicIndicZero),

            _ => throw new FormatException("The specified phone number format is not supported.")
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

    private static string FormatGrouped(string value, char separator)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        ReadOnlySpan<char> digits = value.AsSpan(1);
        string callingCode = PhoneNumberValidator.GetCallingCode(digits);

        if (callingCode.Length == 0)
        {
            return value;
        }

        string nationalNumber = value[(callingCode.Length + 1)..];

        string groupedNationalNumber = callingCode switch
        {
            IranCallingCode => Group(nationalNumber, 3, 3, separator),
            AfghanistanCallingCode => Group(nationalNumber, 2, 3, separator),
            _ => nationalNumber
        };

        return string.Concat(
            "+",
            callingCode,
            separator,
            groupedNationalNumber);
    }

    private static string Group(
        string value,
        int firstGroupLength,
        int secondGroupLength,
        char separator)
    {
        if (value.Length != firstGroupLength + secondGroupLength + 4)
        {
            return value;
        }

        return string.Concat(
            value[..firstGroupLength],
            separator,
            value.Substring(firstGroupLength, secondGroupLength),
            separator,
            value[(firstGroupLength + secondGroupLength)..]);
    }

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
