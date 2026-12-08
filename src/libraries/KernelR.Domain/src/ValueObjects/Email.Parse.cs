using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

internal static class EmailParse
{
    private const char PersianZero = '\u06F0';
    private const char PersianNine = '\u06F9';

    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    internal static string NormalizeOrThrow(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryNormalize(value.AsSpan(), out string? normalized)
            ? normalized
            : throw new ArgumentException("The value is not a valid email address.", nameof(value));
    }

    internal static bool IsValid(string? value)
        => value is not null && TryNormalize(value.AsSpan(), out _);

    internal static bool IsValid(ReadOnlySpan<char> value)
        => TryNormalize(value, out _);

    internal static Email Parse(string value)
        => Parse(value, null);

    internal static Email Parse(string value, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryParse(value.AsSpan(), provider, out Email result)
            ? result
            : throw new FormatException("The value is not a valid email address.");
    }

    internal static Email Parse(ReadOnlySpan<char> value, IFormatProvider? provider)
        => TryParse(value, provider, out Email result)
        ? result
        : throw new FormatException("The value is not a valid email address.");

    internal static bool TryParse(
        string? s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out Email result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParse(s.AsSpan(), provider, out result);
    }

    internal static bool TryParse(
        ReadOnlySpan<char> chars,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out Email result)
    {
        if (!TryNormalize(chars, out string? normalized))
        {
            result = default;
            return false;
        }

        result = Email.CreateValidated(normalized);
        return true;
    }

    private static bool TryNormalize(
        ReadOnlySpan<char> value,
        [NotNullWhen(true)] out string? normalized)
    {
        ReadOnlySpan<char> trimmed = value.Trim();

        if (trimmed.IsEmpty || trimmed.Length > EmailValidator.MaxLength)
        {
            normalized = null;
            return false;
        }

        char[] characters = new char[trimmed.Length];

        for (int index = 0; index < trimmed.Length; index++)
        {
            char character = trimmed[index];

            if (character is >= PersianZero and <= PersianNine)
            {
                character = (char)('0' + character - PersianZero);
            }
            else if (character is >= ArabicIndicZero and <= ArabicIndicNine)
            {
                character = (char)('0' + character - ArabicIndicZero);
            }

            characters[index] = character;
        }

        string candidate = new string(characters).ToLowerInvariant();

        if (!EmailValidator.IsValid(candidate))
        {
            normalized = null;
            return false;
        }

        normalized = candidate;
        return true;
    }
}
