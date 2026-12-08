
using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

internal static class PhoneNumberParse
{
    internal static string NormalizeOrThrow(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!PhoneNumberValidator.TryNormalize(value.AsSpan(), out string normalized))
        {
            throw new ArgumentException(
                "The value is not a valid international phone number.", nameof(value));
        }

        return normalized;
    }

    internal static bool IsValid(string? value)
        => value is not null && PhoneNumberValidator.TryNormalize(value.AsSpan(), out _);

    internal static bool IsValid(ReadOnlySpan<char> value)
        => PhoneNumberValidator.TryNormalize(value, out _);

    internal static PhoneNumber Parse(string value)
        => Parse(value, null);

    internal static PhoneNumber Parse(string value, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryParse(value.AsSpan(), provider, out PhoneNumber result))
        {
            throw new FormatException("The value is not a valid international phone number.");
        }

        return result;
    }

    internal static PhoneNumber Parse(ReadOnlySpan<char> value, IFormatProvider? provider) =>
        TryParse(value, provider, out PhoneNumber result)
            ? result
            : throw new FormatException("The value is not a valid international phone number.");

    internal static bool TryParse(
        string? value,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out PhoneNumber result)
    {
        if (value is null)
        {
            result = default;
            return false;
        }

        return TryParse(value.AsSpan(), provider, out result);
    }

    internal static bool TryParse(
        ReadOnlySpan<char> value,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out PhoneNumber result)
    {
        if (!PhoneNumberValidator.TryNormalize(value, out string normalized))
        {
            result = default;
            return false;
        }

        result = PhoneNumber.CreateValidated(normalized);
        return true;
    }
}
