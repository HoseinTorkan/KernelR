namespace KernelR.Domain.ValueObjects;

internal static class MoneyValidator
{
    internal static void ValidateCurrencyCode(CurrencyCode currencyCode)
    {
        if (currencyCode.IsDefault)
        {
            throw new ArgumentException(
                "The currency code must be a valid, non-default value.",
                nameof(currencyCode));
        }
    }

    internal static bool TryNormalizeAmount(
        ReadOnlySpan<char> value,
        out string normalizedAmount)
    {
        normalizedAmount = string.Empty;

        if (value.IsEmpty)
        {
            return false;
        }

        int index = 0;

        if (value[index] is '+' or '-')
        {
            index++;
        }

        if (index >= value.Length)
        {
            return false;
        }

        int integerStart = index;

        while (index < value.Length && IsAsciiDigit(value[index]))
        {
            index++;
        }

        int firstGroupLength = index - integerStart;

        if (firstGroupLength == 0)
        {
            return false;
        }

        bool hasThousandsSeparator = false;

        while (index < value.Length && value[index] == ',')
        {
            hasThousandsSeparator = true;

            if (firstGroupLength > 3)
            {
                return false;
            }

            index++;

            int groupStart = index;

            while (index < value.Length && IsAsciiDigit(value[index]))
            {
                index++;
            }

            if (index - groupStart != 3)
            {
                return false;
            }
        }

        if (hasThousandsSeparator && firstGroupLength > 3)
        {
            return false;
        }

        if (index < value.Length && value[index] == '.')
        {
            index++;

            int fractionalStart = index;

            while (index < value.Length && IsAsciiDigit(value[index]))
            {
                index++;
            }

            if (index == fractionalStart)
            {
                return false;
            }
        }

        if (index != value.Length)
        {
            return false;
        }

        normalizedAmount = value
            .ToString()
            .Replace(",", string.Empty, StringComparison.Ordinal);

        return true;
    }

    private static bool IsAsciiDigit(char value)
        => value is >= '0' and <= '9';
}
