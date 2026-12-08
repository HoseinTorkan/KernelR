
using System.Globalization;
using System.Text;

namespace KernelR.Domain.ValueObjects;

internal static class PersonNameValidator
{
    private const int MinLength = 2;
    private const int MaxLength = 100;

    internal static string NormalizeOrThrow(string value)
    {
        ArgumentNullException.ThrowIfNull(value, nameof(value));

        return TryNormalize(value.AsSpan(), out string normalizedValue)
            ? normalizedValue
            : throw new ArgumentException(
                $"The person name must contain between {MinLength} and {MaxLength} characters and contain only valid name characters.", nameof(value));
    }

    internal static string NormalizePartOrThrow(string value)
        => NormalizeOrThrow(value);

    internal static bool TryNormalize(ReadOnlySpan<char> value, out string normalizedValue)
    {
        normalizedValue = string.Empty;

        if (value.IsEmpty)
        {
            return false;
        }

        string input;

        try
        {
            input = value.ToString().Normalize(NormalizationForm.FormC);
        }
        catch (ArgumentException)
        {
            return false;
        }

        StringBuilder builder = new(input.Length);

        bool pendingSpace = false;
        bool previousWasLetterOrMark = false;
        bool previousWasSeparator = false;

        foreach (Rune rune in input.EnumerateRunes())
        {
            if (Rune.IsWhiteSpace(rune))
            {
                if (previousWasSeparator)
                {
                    return false;
                }

                if (builder.Length > 0)
                {
                    pendingSpace = true;
                }

                previousWasLetterOrMark = false;
                continue;
            }

            UnicodeCategory category = Rune.GetUnicodeCategory(rune);

            if (IsLetter(category))
            {
                if (pendingSpace)
                {
                    builder.Append(' ');
                    pendingSpace = false;
                }

                builder.Append(rune.ToString());

                previousWasLetterOrMark = true;
                previousWasSeparator = false;
                continue;
            }

            if (IsCombiningMark(category))
            {
                if (!previousWasLetterOrMark || pendingSpace)
                {
                    return false;
                }

                builder.Append(rune.ToString());
                continue;
            }

            if (IsAllowedSeparator(rune))
            {
                if (!previousWasLetterOrMark || pendingSpace)
                {
                    return false;
                }

                builder.Append(rune.ToString());

                previousWasLetterOrMark = false;
                previousWasSeparator = true;
                continue;
            }

            return false;
        }

        if (previousWasSeparator)
        {
            return false;
        }

        if (builder.Length is < MinLength or > MaxLength)
        {
            return false;
        }

        normalizedValue = builder.ToString();
        return true;
    }

    private static bool IsLetter(UnicodeCategory category)
    {
        return category is
            UnicodeCategory.UppercaseLetter or
            UnicodeCategory.LowercaseLetter or
            UnicodeCategory.TitlecaseLetter or
            UnicodeCategory.ModifierLetter or
            UnicodeCategory.OtherLetter;
    }

    private static bool IsCombiningMark(UnicodeCategory category)
    {
        return category is
            UnicodeCategory.NonSpacingMark or
            UnicodeCategory.SpacingCombiningMark or
            UnicodeCategory.EnclosingMark;
    }

    private static bool IsAllowedSeparator(Rune rune)
    {
        return rune.Value is
            '\'' or
            '\u2019' or
            '-' or
            '\u200C';
    }
}
