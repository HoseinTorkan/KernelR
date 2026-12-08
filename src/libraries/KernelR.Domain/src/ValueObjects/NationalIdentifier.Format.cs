namespace KernelR.Domain.ValueObjects;

internal static class NationalIdentifierFormat
{
    private const char PersianZero = '\u06F0';
    private const char ArabicZero = '\u0660';

    internal static string Format(string value, string countryCode)
        => Format(value, countryCode, null);

    internal static string Format(string value, string countryCode, string? format)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(countryCode);

        ReadOnlySpan<char> formatSpan = format.AsSpan();
        ValidateFormat(formatSpan);

        bool includeCountryCode = IncludesCountryCode(formatSpan);
        bool useDash = UsesDash(formatSpan);

        int prefixLength = includeCountryCode ? countryCode.Length + 1 : 0;

        if (useDash)
            ValidateDashFormat(value.Length, countryCode.AsSpan());

        if (value.Length == 0)
            return string.Empty;

        int dashCount = useDash ? 2 : 0;
        int requiredLength = prefixLength + value.Length + dashCount;

        return string.Create(requiredLength,
            (
                Value: value,
                CountryCode: countryCode,
                Format: formatSpan.ToString(),
                PrefixLength: prefixLength,
                IncludeCountryCode: includeCountryCode,
                UseDash: useDash
            ),
            static (destination, state) =>
            {
                if (state.IncludeCountryCode)
                {
                    state.CountryCode.AsSpan().CopyTo(destination);
                    destination[state.CountryCode.Length] = ' ';
                }

                FormatDigits(
                    state.Value.AsSpan(),
                    destination[state.PrefixLength..],
                    state.Format.AsSpan(),
                    state.CountryCode.AsSpan(),
                    state.UseDash);
            });
    }

    internal static bool TryFormat(
        ReadOnlySpan<char> value,
        ReadOnlySpan<char> countryCode,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format)
    {
        charsWritten = 0;

        ValidateFormat(format);

        bool includeCountryCode = IncludesCountryCode(format);
        bool useDash = UsesDash(format);

        int prefixLength = includeCountryCode ? countryCode.Length + 1 : 0;

        if (useDash)
            ValidateDashFormat(value.Length, countryCode);

        if (value.IsEmpty)
            return true;

        int dashCount = useDash ? 2 : 0;
        int requiredLength = prefixLength + value.Length + dashCount;

        if (destination.Length < requiredLength)
            return false;

        if (includeCountryCode)
        {
            countryCode.CopyTo(destination);
            destination[countryCode.Length] = ' ';
        }

        FormatDigits(
            value,
            destination[prefixLength..requiredLength],
            format,
            countryCode,
            useDash);

        charsWritten = requiredLength;
        return true;
    }

    private static bool IncludesCountryCode(ReadOnlySpan<char> format)
        => format.Equals("CG", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CA", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDG", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDA", StringComparison.OrdinalIgnoreCase);

    private static bool UsesDash(ReadOnlySpan<char> format)
        => format.Equals("DG", StringComparison.OrdinalIgnoreCase)
        || format.Equals("DP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("DA", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDG", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDA", StringComparison.OrdinalIgnoreCase);

    private static void FormatDigits(
        ReadOnlySpan<char> source,
        Span<char> destination,
        ReadOnlySpan<char> format,
        ReadOnlySpan<char> countryCode,
        bool useDash)
    {
        char zero = GetZero(format);

        int firstGroupLength = useDash
            ? GetFirstGroupLength(countryCode)
            : 0;

        int secondGroupLength = useDash
            ? GetSecondGroupLength(countryCode)
            : 0;

        int destinationIndex = 0;

        for (int index = 0; index < source.Length; index++)
        {
            if (useDash &&
                (index == firstGroupLength ||
                 index == firstGroupLength + secondGroupLength))
            {
                destination[destinationIndex++] = '-';
            }

            char character = source[index];

            destination[destinationIndex++] =
                character is >= '0' and <= '9'
                    ? (char)(zero + character - '0')
                    : character;
        }
    }

    private static char GetZero(ReadOnlySpan<char> format)
        => format.Equals("P", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("DP", StringComparison.OrdinalIgnoreCase)
        || format.Equals("CDP", StringComparison.OrdinalIgnoreCase)
            ? PersianZero
            : format.Equals("A", StringComparison.OrdinalIgnoreCase)
            || format.Equals("CA", StringComparison.OrdinalIgnoreCase)
            || format.Equals("DA", StringComparison.OrdinalIgnoreCase)
            || format.Equals("CDA", StringComparison.OrdinalIgnoreCase)
                ? ArabicZero
                : '0';

    private static int GetFirstGroupLength(ReadOnlySpan<char> countryCode)
        => countryCode.Equals("IR", StringComparison.OrdinalIgnoreCase)
            ? 3
            : countryCode.Equals("AF", StringComparison.OrdinalIgnoreCase)
                ? 4
                : throw new FormatException(
                    "Dash formatting is not supported for the specified country code.");

    private static int GetSecondGroupLength(ReadOnlySpan<char> countryCode)
        => countryCode.Equals("IR", StringComparison.OrdinalIgnoreCase)
            ? 6
            : countryCode.Equals("AF", StringComparison.OrdinalIgnoreCase)
                ? 4
                : throw new FormatException(
                    "Dash formatting is not supported for the specified country code.");

    private static void ValidateDashFormat(
        int valueLength,
        ReadOnlySpan<char> countryCode)
    {
        int expectedLength = countryCode.Equals("IR", StringComparison.OrdinalIgnoreCase)
            ? 10
            : countryCode.Equals("AF", StringComparison.OrdinalIgnoreCase)
                ? 13
                : throw new FormatException(
                    "Dash formatting is not supported for the specified country code.");

        if (valueLength != expectedLength)
        {
            throw new FormatException(
                "The identifier length is invalid for the specified dash format.");
        }
    }

    private static void ValidateFormat(ReadOnlySpan<char> format)
    {
        if (format.IsEmpty ||
            format.Equals("G", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("P", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("A", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CG", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CP", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CA", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("DG", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("DP", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("DA", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CDG", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CDP", StringComparison.OrdinalIgnoreCase) ||
            format.Equals("CDA", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        throw new FormatException(
            $"The format '{format}' is not supported.");
    }
}
