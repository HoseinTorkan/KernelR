namespace KernelR.Domain.ValueObjects;

internal static class MoneyFormat
{
    private const string DefaultFormat = "G";

    internal static string Format(
        decimal amount,
        CurrencyCode currencyCode,
        string? format,
        IFormatProvider? provider)
    {
        string numericFormat = NormalizeFormat(format);

        ValidateFormat(numericFormat);

        string formattedAmount = amount.ToString(
            numericFormat,
            provider);

        return string.Concat(
            formattedAmount,
            " ",
            currencyCode.Value);
    }

    internal static bool TryFormat(
        decimal amount,
        CurrencyCode currencyCode,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
    {
        charsWritten = 0;

        string numericFormat = NormalizeFormat(format);

        ValidateFormat(numericFormat);

        string formattedValue = Format(
            amount,
            currencyCode,
            numericFormat,
            provider);

        if (formattedValue.Length > destination.Length)
        {
            return false;
        }

        formattedValue.AsSpan().CopyTo(destination);

        charsWritten = formattedValue.Length;

        return true;
    }

    private static string NormalizeFormat(string? format)
        => string.IsNullOrEmpty(format)
            ? DefaultFormat
            : format;

    private static string NormalizeFormat(ReadOnlySpan<char> format)
        => format.IsEmpty
            ? DefaultFormat
            : format.ToString();

    private static void ValidateFormat(string format)
    {
        if (IsCurrencyOrPercentFormat(format))
        {
            throw new FormatException(
                "Currency and percentage format specifiers are not supported by Money.");
        }
    }

    private static bool IsCurrencyOrPercentFormat(string format)
    {
        if (format.Length == 0)
        {
            return false;
        }

        char specifier = format[0];

        if (specifier is not ('C' or 'c' or 'P' or 'p'))
        {
            return false;
        }

        for (int index = 1; index < format.Length; index++)
        {
            if (!char.IsAsciiDigit(format[index]))
            {
                return false;
            }
        }

        return true;
    }
}
