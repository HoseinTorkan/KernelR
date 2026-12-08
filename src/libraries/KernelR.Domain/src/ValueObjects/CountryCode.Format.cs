namespace KernelR.Domain.ValueObjects;

internal static class CountryCodeFormat
{
    internal static string Format(string value)
        => value;

    internal static string Format(string value, string? format)
        => string.IsNullOrEmpty(format) || format.Equals("G", StringComparison.OrdinalIgnoreCase)
            ? value
            : throw new FormatException($"The '{format}' format specifier is not supported.");

    internal static bool TryFormat(
        string value,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format)
    {
        if (!format.IsEmpty &&
            !format.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            throw new FormatException(
                $"The '{format}' format specifier is not supported.");
        }

        if (!value.AsSpan().TryCopyTo(destination))
        {
            charsWritten = 0;
            return false;
        }

        charsWritten = value.Length;
        return true;
    }
}
