namespace KernelR.Domain.ValueObjects;

internal static class PersonNameFormat
{
    internal static string Format(string value, string? format, IFormatProvider? formatProvider)
    {
        string formatSpecifier = NormalizeFormat(format);

        return formatSpecifier switch
        {
            "G" => value,
            _ => throw new FormatException(
                $"The '{formatSpecifier}' format specifier is not supported.")
        };
    }

    internal static bool TryFormat(string value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? formatProvider)
    {
        charsWritten = 0;

        if (!IsGeneralFormat(format))
            return false;

        if (!value.AsSpan().TryCopyTo(destination))
            return false;

        charsWritten = value.Length;
        return true;
    }

    private static string NormalizeFormat(string? format)
        => string.IsNullOrEmpty(format)
        ? "G"
        : format.ToUpperInvariant();

    private static bool IsGeneralFormat(ReadOnlySpan<char> format)
        => format.IsEmpty
        || format.Equals("G", StringComparison.OrdinalIgnoreCase);
}
