namespace KernelR.Domain.ValueObjects;

internal static class NumberFormat
{
    private const char PersianZero = '\u06F0';
    private const char PersianNine = '\u06F9';

    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    internal static string Format(string value)
        => value;

    internal static string Format(
        string value,
        string? format,
        IFormatProvider? formatProvider)
    {
        ArgumentNullException.ThrowIfNull(value);

        ReadOnlySpan<char> formatSpan = format.AsSpan();
        ValidateFormat(formatSpan);

        if (value.Length == 0)
            return string.Empty;

        char[] buffer = value.ToCharArray();

        if (formatSpan.IsEmpty || formatSpan[0] is 'G' or 'g')
            return new string(buffer);

        char zero = GetZero(formatSpan[0]);

        for (int index = 0; index < buffer.Length; index++)
            buffer[index] = (char)(zero + buffer[index] - '0');

        return new string(buffer);
    }

    internal static bool TryFormat(
        ReadOnlySpan<char> value,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? formatProvider)
    {
        charsWritten = 0;

        ValidateFormat(format);

        if (value.IsEmpty)
            return true;

        if (destination.Length < value.Length)
            return false;

        if (format.IsEmpty || format[0] is 'G' or 'g')
        {
            value.CopyTo(destination);
        }
        else
        {
            char zero = GetZero(format[0]);

            for (int index = 0; index < value.Length; index++)
                destination[index] = (char)(zero + value[index] - '0');
        }

        charsWritten = value.Length;
        return true;
    }

    private static char GetZero(char format)
        => format is 'P' or 'p'
            ? PersianZero
            : ArabicIndicZero;

    private static void ValidateFormat(ReadOnlySpan<char> format)
    {
        if (format.IsEmpty ||
            (format.Length == 1 &&
             format[0] is 'G' or 'g' or 'P' or 'p' or 'A' or 'a'))
        {
            return;
        }

        throw new FormatException(
            $"The format '{format}' is not supported.");
    }
}
