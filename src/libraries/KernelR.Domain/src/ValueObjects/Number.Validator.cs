namespace KernelR.Domain.ValueObjects;

internal static class NumberValidator
{
    private const char PersianZero = '\u06F0';
    private const char PersianNine = '\u06F9';

    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    internal static bool IsValid(string? value)
        => value is not null && IsValid(value.AsSpan());

    internal static bool IsValid(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
        {
            return false;
        }

        foreach (char character in value)
        {
            if (!TryConvertDigit(character, out _))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool TryConvertDigit(char character, out char asciiDigit)
    {
        if (character is >= '0' and <= '9')
        {
            asciiDigit = character;
            return true;
        }

        if (character is >= PersianZero and <= PersianNine)
        {
            asciiDigit = (char)('0' + character - PersianZero);
            return true;
        }

        if (character is >= ArabicIndicZero and <= ArabicIndicNine)
        {
            asciiDigit = (char)('0' + character - ArabicIndicZero);
            return true;
        }

        asciiDigit = default;
        return false;
    }
}
