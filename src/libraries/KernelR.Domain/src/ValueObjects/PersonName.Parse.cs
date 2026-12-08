
namespace KernelR.Domain.ValueObjects;

internal static class PersonNameParse
{
    internal static PersonName Parse(string? value, IFormatProvider? provider)
    {
        if (!TryParse(value, provider, out PersonName result))
        {
            throw new FormatException("The specified person name has an invalid format.");
        }

        return result;
    }

    internal static PersonName Parse(ReadOnlySpan<char> value, IFormatProvider? provider)
    {
        if (!TryParse(value, provider, out PersonName result))
        {
            throw new FormatException("The specified person name has an invalid format.");
        }

        return result;
    }

    internal static bool TryParse(string? value, IFormatProvider? provider, out PersonName result)
    {
        return TryParse(value.AsSpan(), provider, out result);
    }

    internal static bool TryParse(
        ReadOnlySpan<char> value,
        IFormatProvider? provider,
        out PersonName result)
    {
        result = default;

        if (!PersonNameValidator.TryNormalize(value, out string normalizedValue))
        {
            return false;
        }

        result = PersonName.CreateValidated(normalizedValue);
        return true;
    }
}
