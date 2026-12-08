using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

internal static class NumberParse
{
    internal static string NormalizeOrThrow(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryNormalize(value.AsSpan(), out string? normalizedValue)
            ? normalizedValue
            : throw new ArgumentException(
                "The value must contain only supported decimal digits.",
                nameof(value));
    }

    internal static Number Parse(string s)
        => Parse(s, null);

    internal static Number Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);

        return TryParse(s, provider, out Number result)
            ? result
            : throw new FormatException("The input is not a valid Number.");
    }

    internal static Number Parse(ReadOnlySpan<char> s)
        => Parse(s, null);

    internal static Number Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => TryParse(s, provider, out Number result)
            ? result
            : throw new FormatException("The input is not a valid Number.");

    internal static bool TryParse(string? s, out Number result)
        => TryParse(s, null, out result);

    internal static bool TryParse(string? s, IFormatProvider? provider, out Number result)
        => TryParse(s.AsSpan(), provider, out result);

    internal static bool TryParse(ReadOnlySpan<char> s, out Number result)
        => TryParse(s, null, out result);

    internal static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Number result)
    {
        if (TryNormalize(s, out string? normalizedValue))
        {
            result = Number.CreateValidated(normalizedValue);
            return true;
        }

        result = default;
        return false;
    }

    private static bool TryNormalize(
        ReadOnlySpan<char> value,
        [NotNullWhen(true)] out string? normalizedValue)
    {
        if (!NumberValidator.IsValid(value))
        {
            normalizedValue = null;
            return false;
        }

        char[] characters = new char[value.Length];

        for (int index = 0; index < value.Length; index++)
        {
            NumberValidator.TryConvertDigit(value[index], out char asciiDigit);
            characters[index] = asciiDigit;
        }

        normalizedValue = new string(characters);
        return true;
    }
}
