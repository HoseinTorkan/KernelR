
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace KernelR.Domain.ValueObjects;

internal static class MoneyParse
{
    private const NumberStyles AmountStyles =
        NumberStyles.AllowLeadingSign |
        NumberStyles.AllowDecimalPoint;

    internal static Money Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryParse(value.AsSpan(), out Money result)
            ? result
            : throw new FormatException(
                "The input string is not a valid monetary value.");
    }

    internal static Money Parse(ReadOnlySpan<char> value)
        => TryParse(value, out Money result)
            ? result
            : throw new FormatException(
                "The input string is not a valid monetary value.");

    internal static bool TryParse(
        [NotNullWhen(true)] string? value,
        out Money result)
    {
        if (value is null)
        {
            result = default;
            return false;
        }

        return TryParse(value.AsSpan(), out result);
    }

    internal static bool TryParse(
        ReadOnlySpan<char> value,
        out Money result)
    {
        result = default;

        value = value.Trim();

        if (value.IsEmpty)
        {
            return false;
        }

        int separatorIndex = value.LastIndexOf(' ');

        if (separatorIndex <= 0 || separatorIndex == value.Length - 1)
        {
            return false;
        }

        ReadOnlySpan<char> amountPart =
            value[..separatorIndex];

        ReadOnlySpan<char> currencyPart =
            value[(separatorIndex + 1)..];

        if (currencyPart.IsEmpty ||
            currencyPart.Contains(' '))
        {
            return false;
        }

        if (!MoneyValidator.TryNormalizeAmount(
            amountPart,
            out string normalizedAmount))
        {
            return false;
        }

        if (!decimal.TryParse(
            normalizedAmount,
            AmountStyles,
            CultureInfo.InvariantCulture,
            out decimal amount))
        {
            return false;
        }

        if (!CurrencyCodeParse.TryParse(
            currencyPart,
            CultureInfo.InvariantCulture,
            out CurrencyCode currencyCode))
        {
            return false;
        }

        result = Money.CreateValidated(amount, currencyCode);

        return true;
    }
}
