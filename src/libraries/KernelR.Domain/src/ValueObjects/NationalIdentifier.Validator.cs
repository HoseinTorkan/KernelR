namespace KernelR.Domain.ValueObjects;

internal static class NationalIdentifierValidator
{
    private const int IranianNationalCodeLength = 10;
    private const int AfghanNationalIdLength = 13;

    private const char PersianZero = '\u06F0';
    private const char PersianNine = '\u06F9';

    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    internal static bool TryNormalize(
        ReadOnlySpan<char> value,
        string countryCode,
        out string normalizedValue)
    {
        normalizedValue = string.Empty;

        return countryCode switch
        {
            "IR" => TryNormalizeIranianNationalCode(value, out normalizedValue),
            "AF" => TryNormalizeAfghanNationalId(value, out normalizedValue),
            _ => false
        };
    }

    private static bool TryNormalizeIranianNationalCode(
        ReadOnlySpan<char> value,
        out string normalizedValue)
    {
        normalizedValue = string.Empty;

        if (!TryNormalizeDigits(value, IranianNationalCodeLength, out string digits))
            return false;

        ReadOnlySpan<char> normalizedDigits = digits.AsSpan();

        if (AreAllDigitsIdentical(normalizedDigits))
            return false;

        if (!HasValidIranianCheckDigit(normalizedDigits))
            return false;

        normalizedValue = digits;
        return true;
    }

    private static bool TryNormalizeAfghanNationalId(ReadOnlySpan<char> value, out string normalizedValue)
        => TryNormalizeDigits(value, AfghanNationalIdLength, out normalizedValue);

    private static bool TryNormalizeDigits(
        ReadOnlySpan<char> value,
        int expectedLength,
        out string normalizedValue)
    {
        normalizedValue = string.Empty;

        Span<char> digits = stackalloc char[expectedLength];
        int digitCount = 0;

        foreach (char character in value)
        {
            if (IsIgnoredCharacter(character))
                continue;

            if (digitCount >= expectedLength ||
                !TryNormalizeDigit(character, out char digit))
            {
                return false;
            }

            digits[digitCount++] = digit;
        }

        if (digitCount != expectedLength)
            return false;

        normalizedValue = new string(digits);
        return true;
    }

    private static bool HasValidIranianCheckDigit(ReadOnlySpan<char> digits)
    {
        int sum = 0;

        for (int index = 0; index < IranianNationalCodeLength - 1; index++)
            sum += (digits[index] - '0') * (IranianNationalCodeLength - index);

        int remainder = sum % 11;
        int checkDigit = digits[^1] - '0';

        return remainder < 2
            ? checkDigit == remainder
            : checkDigit == 11 - remainder;
    }

    private static bool AreAllDigitsIdentical(ReadOnlySpan<char> digits)
    {
        char firstDigit = digits[0];

        for (int index = 1; index < digits.Length; index++)
        {
            if (digits[index] != firstDigit)
                return false;
        }

        return true;
    }

    private static bool IsIgnoredCharacter(char character)
        => character is ' ' or '-' or '\t';

    private static bool TryNormalizeDigit(char character, out char digit)
    {
        if (character is >= '0' and <= '9')
        {
            digit = character;
            return true;
        }

        if (character is >= PersianZero and <= PersianNine)
        {
            digit = (char)('0' + character - PersianZero);
            return true;
        }

        if (character is >= ArabicIndicZero and <= ArabicIndicNine)
        {
            digit = (char)('0' + character - ArabicIndicZero);
            return true;
        }

        digit = default;
        return false;
    }
}
