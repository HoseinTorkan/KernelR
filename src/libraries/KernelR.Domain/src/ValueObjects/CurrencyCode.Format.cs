namespace KernelR.Domain.ValueObjects;

internal static class CurrencyCodeFormat
{
    internal static string Format(string value, string? format, IFormatProvider? formatProvider)
        => string.IsNullOrEmpty(format) || string.Equals(format, "G", StringComparison.OrdinalIgnoreCase)
            ? value
            : throw new FormatException($"The '{format}' format specifier is not supported.");

    internal static bool TryFormat(string value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        charsWritten = 0;

        if (!format.IsEmpty && !format.Equals("G", StringComparison.OrdinalIgnoreCase))
            throw new FormatException(
                $"The '{format}' format specifier is not supported.");

        if (destination.Length < value.Length)
            return false;

        value.AsSpan().CopyTo(destination);

        charsWritten = value.Length;

        return true;
    }
}
