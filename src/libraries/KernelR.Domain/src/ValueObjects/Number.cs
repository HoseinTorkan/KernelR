using KernelR.Domain.ValueObjects.Abstraction;
using System.Collections;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a sequence of decimal digits.
/// </summary>
/// <remarks>
/// <para>
/// The value is normalized to ASCII digits when created. ASCII, Persian, and
/// Arabic-Indic digits are supported as input.
/// </para>
/// <para>
/// Leading zeros are preserved, and the original length of the digit sequence
/// is maintained. The value is treated as a string rather than a numeric value.
/// </para>
/// <para>
/// Formatting and comparison are culture-independent. String-based search
/// operations use ordinal comparison by default unless a comparison type is specified.
/// </para>
/// <para>
/// The default instance represents an empty digit sequence.
/// </para>
/// </remarks>
public readonly record struct Number :
    IValueObject,
    IParsable<Number>,
    ISpanParsable<Number>,
    IFormattable,
    ISpanFormattable,
    IEnumerable<char>,
    IComparable<Number>
{
    private readonly string? _value;

    /// <summary>
    /// Gets the normalized sequence of ASCII digits.
    /// </summary>
    /// <value>
    /// The normalized digit sequence, or an empty string if this instance is in its default state.
    /// </value>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the number of digits in the sequence.
    /// </summary>
    /// <value>The number of characters in the normalized digit sequence.</value>
    public int Length => Value.Length;

    /// <summary>
    /// Gets a value indicating whether the digit sequence is empty.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if the sequence contains no digits; otherwise,
    /// <see langword="false"/>.
    /// </value>
    public bool IsEmpty => Length == 0;

    /// <summary>
    /// Gets a value indicating whether this instance is in its default state.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if this instance was initialized as the default value;
    /// otherwise, <see langword="false"/>.
    /// </value>
    public bool IsDefault => _value is null;

    /// <summary>
    /// Gets the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to get.</param>
    /// <value>The character at the specified index.</value>
    /// <exception cref="IndexOutOfRangeException">
    /// <paramref name="index"/> is less than zero or greater than or equal to
    /// <see cref="Length"/>.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Initializes a new instance of the <see cref="Number"/> structure.
    /// </summary>
    /// <param name="value">
    /// The digit sequence to normalize. ASCII, Persian, and Arabic-Indic digits are supported.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> contains unsupported characters or is empty.
    /// </exception>
    public Number(string value)
        => _value = NumberParse.NormalizeOrThrow(value);

    private Number(string normalizedValue, bool _)
        => _value = normalizedValue;

    /// <summary>
    /// Creates a new instance from an already validated and normalized value.
    /// </summary>
    /// <param name="normalizedValue">The validated sequence of ASCII digits.</param>
    /// <returns>A <see cref="Number"/> containing the specified normalized value.</returns>
    /// <remarks>
    /// This method does not perform validation or normalization. The caller must
    /// ensure that <paramref name="normalizedValue"/> contains only ASCII digits.
    /// </remarks>
    internal static Number CreateValidated(string normalizedValue)
        => new(normalizedValue, true);

    /// <summary>
    /// Determines whether the specified string represents a valid digit sequence.
    /// </summary>
    /// <param name="value">The string to validate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> represents a valid digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(string? value)
        => NumberValidator.IsValid(value);

    /// <summary>
    /// Determines whether the specified character span represents a valid digit sequence.
    /// </summary>
    /// <param name="value">The character span to validate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> represents a valid digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> value)
        => NumberValidator.IsValid(value);

    /// <summary>
    /// Converts the specified string representation to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The string representation to parse.</param>
    /// <returns>The parsed <see cref="Number"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> contains unsupported characters or is empty.
    /// </exception>
    public static Number Parse(string s)
        => NumberParse.Parse(s, null);

    /// <summary>
    /// Converts the specified string representation to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The string representation to parse.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because parsing is culture-independent.
    /// </param>
    /// <returns>The parsed <see cref="Number"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> contains unsupported characters or is empty.
    /// </exception>
    public static Number Parse(string s, IFormatProvider? provider)
        => NumberParse.Parse(s, provider);

    /// <summary>
    /// Converts the specified character span to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <returns>The parsed <see cref="Number"/>.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> contains unsupported characters or is empty.
    /// </exception>
    public static Number Parse(ReadOnlySpan<char> s)
        => NumberParse.Parse(s, null);

    /// <summary>
    /// Converts the specified character span to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because parsing is culture-independent.
    /// </param>
    /// <returns>The parsed <see cref="Number"/>.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> contains unsupported characters or is empty.
    /// </exception>
    public static Number Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => NumberParse.Parse(s, provider);

    /// <summary>
    /// Tries to convert the specified string representation to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The string representation to parse.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed <see cref="Number"/> if the
    /// conversion succeeded, or the default value if the conversion failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="s"/> was successfully parsed;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, out Number result)
        => NumberParse.TryParse(s, out result);

    /// <summary>
    /// Tries to convert the specified string representation to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The string representation to parse.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because parsing is culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed <see cref="Number"/> if the
    /// conversion succeeded, or the default value if the conversion failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="s"/> was successfully parsed;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out Number result)
        => NumberParse.TryParse(s, provider, out result);

    /// <summary>
    /// Tries to convert the specified character span to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed <see cref="Number"/> if the
    /// conversion succeeded, or the default value if the conversion failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="s"/> was successfully parsed;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, out Number result)
        => NumberParse.TryParse(s, out result);

    /// <summary>
    /// Tries to convert the specified character span to a <see cref="Number"/>.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because parsing is culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed <see cref="Number"/> if the
    /// conversion succeeded, or the default value if the conversion failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="s"/> was successfully parsed;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Number result)
        => NumberParse.TryParse(s, provider, out result);

    /// <summary>
    /// Determines whether the digit sequence contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> occurs in the digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the digit sequence contains the specified string using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> occurs in the digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool Contains(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.Contains(Value, value);
    }

    /// <summary>
    /// Determines whether the digit sequence contains the specified string using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> occurs in the digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool Contains(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.Contains(Value, value, comparisonType);
    }

    /// <summary>
    /// Determines whether the digit sequence contains the specified character span using ordinal comparison.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> occurs in the digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value)
        => StringOperations.Contains(Value, value, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the digit sequence contains the specified character span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> occurs in the digit sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the digit sequence starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare with the first character of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence starts with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the digit sequence starts with the specified string using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare with the beginning of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence starts with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool StartsWith(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.StartsWith(Value, value);
    }

    /// <summary>
    /// Determines whether the digit sequence starts with the specified string using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare with the beginning of the digit sequence.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence starts with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool StartsWith(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.StartsWith(Value, value, comparisonType);
    }

    /// <summary>
    /// Determines whether the digit sequence starts with the specified character span using ordinal comparison.
    /// </summary>
    /// <param name="value">The character span to compare with the beginning of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence starts with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value)
        => StringOperations.StartsWith(Value, value, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the digit sequence starts with the specified character span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare with the beginning of the digit sequence.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence starts with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the digit sequence ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare with the last character of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence ends with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the digit sequence ends with the specified string using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare with the end of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence ends with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool EndsWith(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.EndsWith(Value, value);
    }

    /// <summary>
    /// Determines whether the digit sequence ends with the specified string using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare with the end of the digit sequence.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence ends with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool EndsWith(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.EndsWith(Value, value, comparisonType);
    }

    /// <summary>
    /// Determines whether the digit sequence ends with the specified character span using ordinal comparison.
    /// </summary>
    /// <param name="value">The character span to compare with the end of the digit sequence.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence ends with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value)
        => StringOperations.EndsWith(Value, value, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the digit sequence ends with the specified character span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare with the end of the digit sequence.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// <see langword="true"/> if the digit sequence ends with <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character,
    /// starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOf(char value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character
    /// within the specified range.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int IndexOf(char value, int startIndex, int count)
        => StringOperations.IndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOf(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int IndexOf(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string,
    /// starting at the specified index, using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOf(string value, int startIndex)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, startIndex);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string,
    /// starting at the specified index and using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int IndexOf(string value, int startIndex, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, startIndex, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string
    /// within the specified range, using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int IndexOf(string value, int startIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, startIndex, count);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string
    /// within the specified range, using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, startIndex, count, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character span
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the span is not found.
    /// </returns>
    public int IndexOf(ReadOnlySpan<char> value)
        => StringOperations.IndexOf(Value, value, StringComparison.Ordinal);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character span
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="value"/>,
    /// or -1 if the span is not found.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character,
    /// searching backward from the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(char value, int startIndex)
        => StringOperations.LastIndexOf(Value, value, startIndex);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character
    /// within the specified range.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the character is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(char value, int startIndex, int count)
        => StringOperations.LastIndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOf(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int LastIndexOf(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string,
    /// searching backward from the specified index using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(string value, int startIndex)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, startIndex);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string,
    /// searching backward from the specified index using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, startIndex, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string
    /// within the specified range using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, startIndex, count);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string
    /// within the specified range using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the string is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, startIndex, count, comparisonType);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character span
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the span is not found.
    /// </returns>
    public int LastIndexOf(ReadOnlySpan<char> value)
        => StringOperations.LastIndexOf(Value, value, StringComparison.Ordinal);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character span
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of <paramref name="value"/>,
    /// or -1 if the span is not found.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Reports the zero-based index of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOfAny(char[] anyOf)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.IndexOfAny(Value, anyOf);
    }

    /// <summary>
    /// Reports the zero-based index of any character in the specified array,
    /// starting at the specified index.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOfAny(char[] anyOf, int startIndex)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.IndexOfAny(Value, anyOf, startIndex);
    }

    /// <summary>
    /// Reports the zero-based index of any character in the specified array
    /// within the specified range.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <param name="startIndex">The zero-based starting index of the search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int IndexOfAny(char[] anyOf, int startIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.IndexOfAny(Value, anyOf, startIndex, count);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.LastIndexOfAny(Value, anyOf);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of any character in the specified array,
    /// searching backward from the specified index.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf, int startIndex)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.LastIndexOfAny(Value, anyOf, startIndex);
    }

    /// <summary>
    /// Reports the zero-based index of the last occurrence of any character in the specified array
    /// within the specified range.
    /// </summary>
    /// <param name="anyOf">An array of characters to search for.</param>
    /// <param name="startIndex">The zero-based starting index of the backward search.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence of any character in
    /// <paramref name="anyOf"/>, or -1 if no character is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(anyOf);
        return StringOperations.LastIndexOfAny(Value, anyOf, startIndex, count);
    }

    /// <summary>
    /// Retrieves a substring from this instance, starting at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index of the substring.</param>
    /// <returns>
    /// A string equivalent to the substring that begins at <paramref name="startIndex"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Substring(int startIndex)
        => StringOperations.Substring(Value, startIndex);

    /// <summary>
    /// Retrieves a substring from this instance, starting at the specified index
    /// and having the specified length.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index of the substring.</param>
    /// <param name="length">The number of characters in the substring.</param>
    /// <returns>
    /// A string equivalent to the substring of the specified length.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="length"/> is outside the valid range.
    /// </exception>
    public string Substring(int startIndex, int length)
        => StringOperations.Substring(Value, startIndex, length);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified character
    /// are replaced with another character.
    /// </summary>
    /// <param name="oldValue">The character to replace.</param>
    /// <param name="newValue">The character that replaces <paramref name="oldValue"/>.</param>
    /// <returns>
    /// A string equivalent to this instance with the replacements applied.
    /// </returns>
    public string Replace(char oldValue, char newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced using ordinal comparison.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">
    /// The string that replaces <paramref name="oldValue"/>, or
    /// <see langword="null"/> to remove the occurrences of <paramref name="oldValue"/>.
    /// </param>
    /// <returns>A string with the replacements applied.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="oldValue"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="oldValue"/> is an empty string.
    /// </exception>
    public string Replace(string oldValue, string? newValue)
    {
        ArgumentNullException.ThrowIfNull(oldValue);
        return StringOperations.Replace(Value, oldValue, newValue);
    }

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced using the specified comparison rules.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">
    /// The string that replaces <paramref name="oldValue"/>, or
    /// <see langword="null"/> to remove the occurrences of <paramref name="oldValue"/>.
    /// </param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>A string with the replacements applied.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="oldValue"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="oldValue"/> is an empty string, or
    /// <paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.
    /// </exception>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(oldValue);
        return StringOperations.Replace(Value, oldValue, newValue, comparisonType);
    }

    /// <summary>
    /// Inserts the specified string at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based index at which to insert the string.</param>
    /// <param name="value">The string to insert.</param>
    /// <returns>A new string containing the inserted value.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Insert(int startIndex, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.Insert(Value, startIndex, value);
    }

    /// <summary>
    /// Removes all characters from the specified index to the end of this instance.
    /// </summary>
    /// <param name="startIndex">The zero-based index at which to begin removing characters.</param>
    /// <returns>A new string with the specified characters removed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Remove(int startIndex)
        => StringOperations.Remove(Value, startIndex);

    /// <summary>
    /// Removes the specified number of characters from the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based index at which to begin removing characters.</param>
    /// <param name="count">The number of characters to remove.</param>
    /// <returns>A new string with the specified characters removed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside the valid range.
    /// </exception>
    public string Remove(int startIndex, int count)
        => StringOperations.Remove(Value, startIndex, count);

    /// <summary>
    /// Right-aligns the characters in this instance by padding the left side
    /// with spaces to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The number of characters in the resulting string.</param>
    /// <returns>
    /// A string padded on the left with spaces, or this instance's value if
    /// <paramref name="totalWidth"/> is less than or equal to its length.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="totalWidth"/> is negative.
    /// </exception>
    public string PadLeft(int totalWidth)
        => StringOperations.PadLeft(Value, totalWidth);

    /// <summary>
    /// Right-aligns the characters in this instance by padding the left side
    /// with the specified character to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The number of characters in the resulting string.</param>
    /// <param name="paddingChar">The character used to pad the left side.</param>
    /// <returns>
    /// A string padded on the left with <paramref name="paddingChar"/>, or
    /// this instance's value if <paramref name="totalWidth"/> is less than or equal to its length.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="totalWidth"/> is negative.
    /// </exception>
    public string PadLeft(int totalWidth, char paddingChar)
        => StringOperations.PadLeft(Value, totalWidth, paddingChar);

    /// <summary>
    /// Left-aligns the characters in this instance by padding the right side
    /// with spaces to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The number of characters in the resulting string.</param>
    /// <returns>
    /// A string padded on the right with spaces, or this instance's value if
    /// <paramref name="totalWidth"/> is less than or equal to its length.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="totalWidth"/> is negative.
    /// </exception>
    public string PadRight(int totalWidth)
        => StringOperations.PadRight(Value, totalWidth);

    /// <summary>
    /// Left-aligns the characters in this instance by padding the right side
    /// with the specified character to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The number of characters in the resulting string.</param>
    /// <param name="paddingChar">The character used to pad the right side.</param>
    /// <returns>
    /// A string padded on the right with <paramref name="paddingChar"/>, or
    /// this instance's value if <paramref name="totalWidth"/> is less than or equal to its length.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="totalWidth"/> is negative.
    /// </exception>
    public string PadRight(int totalWidth, char paddingChar)
        => StringOperations.PadRight(Value, totalWidth, paddingChar);

    /// <summary>
    /// Copies the characters of this instance into a new character array.
    /// </summary>
    /// <returns>A character array containing the characters of this instance.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Copies a range of characters from this instance into a new character array.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index of the range.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A character array containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="length"/> is outside the valid range.
    /// </exception>
    public char[] ToCharArray(int startIndex, int length)
        => StringOperations.ToCharArray(Value, startIndex, length);

    /// <summary>
    /// Attempts to copy the digit sequence into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span into which the characters are copied.</param>
    /// <returns>
    /// <see langword="true"/> if the characters were copied successfully;
    /// otherwise, <see langword="false"/> if the destination is too small.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Copies the digit sequence into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span into which the characters are copied.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="destination"/> is shorter than the digit sequence.
    /// </exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Copies the specified number of characters from this instance to a destination array.
    /// </summary>
    /// <param name="sourceIndex">The zero-based index in this instance at which copying begins.</param>
    /// <param name="destination">The array that receives the copied characters.</param>
    /// <param name="destinationIndex">The zero-based index in <paramref name="destination"/> at which copying begins.</param>
    /// <param name="count">The number of characters to copy.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="destination"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// One or more index or count arguments are outside the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The destination array does not have sufficient space, or the specified ranges overlap
    /// in a way that is not supported.
    /// </exception>
    public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(destination);
        StringOperations.CopyTo(Value, sourceIndex, destination, destinationIndex, count);
    }

    /// <summary>
    /// Returns a read-only span over the digit sequence.
    /// </summary>
    /// <returns>A read-only span containing the characters of this instance.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>
    /// Returns a read-only span starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index of the span.</param>
    /// <returns>A read-only span containing the characters from the specified index to the end.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>
    /// Returns a read-only span over the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting index of the span.</param>
    /// <param name="length">The number of characters in the span.</param>
    /// <returns>A read-only span containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> or <paramref name="length"/> is outside the valid range.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>
    /// Returns read-only memory over the digit sequence.
    /// </summary>
    /// <returns>A read-only memory region containing the characters of this instance.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>
    /// Returns read-only memory starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index of the memory region.</param>
    /// <returns>A read-only memory region containing the characters from the specified index to the end.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>
    /// Returns read-only memory over the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting index of the memory region.</param>
    /// <param name="length">The number of characters in the memory region.</param>
    /// <returns>A read-only memory region containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> or <paramref name="length"/> is outside the valid range.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    /// <summary>
    /// Compares this instance with another <see cref="Number"/> using ordinal,
    /// lexicographical comparison of their normalized digit sequences.
    /// </summary>
    /// <param name="other">The <see cref="Number"/> to compare with this instance.</param>
    /// <returns>
    /// A value that indicates the relative order of the instances:
    /// less than zero if this instance precedes <paramref name="other"/>;
    /// zero if they are equal; or greater than zero if this instance follows <paramref name="other"/>.
    /// The comparison is lexicographical and does not interpret the sequences as numeric values.
    /// </returns>
    public int CompareTo(Number other)
        => StringOperations.Compare(Value, other.Value);

    /// <summary>
    /// Determines whether this instance is equal to another <see cref="Number"/>
    /// using ordinal comparison of their normalized digit sequences.
    /// </summary>
    /// <param name="other">The <see cref="Number"/> to compare with this instance.</param>
    /// <returns>
    /// <see langword="true"/> if the normalized values are equal; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Equals(Number other)
        => StringOperations.Equals(Value, other.Value);

    /// <summary>
    /// Returns the hash code for this instance based on its normalized value.
    /// </summary>
    /// <returns>A hash code for the normalized digit sequence.</returns>
    public override int GetHashCode()
        => StringOperations.GetHashCode(Value);

    /// <summary>
    /// Determines whether one <see cref="Number"/> is less than another
    /// using ordinal comparison.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> is less than
    /// <paramref name="right"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator <(Number left, Number right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Number"/> is less than or equal to another
    /// using ordinal comparison.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> is less than or equal to
    /// <paramref name="right"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator <=(Number left, Number right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Number"/> is greater than another
    /// using ordinal comparison.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> is greater than
    /// <paramref name="right"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator >(Number left, Number right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Number"/> is greater than or equal to another
    /// using ordinal comparison.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> is greater than or equal to
    /// <paramref name="right"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator >=(Number left, Number right)
        => left.CompareTo(right) >= 0;

    /// <summary>
    /// Returns an enumerator that iterates through the digits of the number.
    /// </summary>
    /// <returns>An enumerator for the digits.</returns>
    public IEnumerator<char> GetEnumerator()
        => ((IEnumerable<char>)Value).GetEnumerator();

    /// <summary>
    /// Returns an enumerator that iterates through the digits of the number.
    /// </summary>
    /// <returns>An enumerator for the digits.</returns>
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    /// <summary>
    /// Returns the normalized digit sequence.
    /// </summary>
    /// <returns>The normalized sequence of ASCII digits.</returns>
    public override string ToString()
        => NumberFormat.Format(Value);

    /// <summary>
    /// Formats the digit sequence using the specified format.
    /// </summary>
    /// <param name="format">
    /// The format string. Supported format specifiers are G for ASCII digits,
    /// P for Persian digits, and A for Arabic-Indic digits. A null or empty
    /// format uses the general format.
    /// </param>
    /// <param name="formatProvider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because formatting is culture-independent.
    /// </param>
    /// <returns>The formatted digit sequence.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> contains an unsupported format specifier.
    /// </exception>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => NumberFormat.Format(Value, format, formatProvider);

    /// <summary>
    /// Tries to format the digit sequence into the specified character span.
    /// </summary>
    /// <param name="destination">The span into which the formatted characters are written.</param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters written to
    /// <paramref name="destination"/>.
    /// </param>
    /// <param name="format">
    /// The format string. Supported format specifiers are G for ASCII digits,
    /// P for Persian digits, and A for Arabic-Indic digits. An empty format
    /// uses the general format.
    /// </param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because formatting is culture-independent.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the formatted characters were written;
    /// <see langword="false"/> if <paramref name="destination"/> is too small.
    /// </returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format.
    /// </exception>
    /// <remarks>
    /// If the destination is too small, the method returns
    /// <see langword="false"/> and sets <paramref name="charsWritten"/> to zero.
    /// </remarks>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => NumberFormat.TryFormat(StringOperations.AsSpan(Value), destination, out charsWritten, format, provider);

    /// <summary>
    /// Converts a <see cref="Number"/> to its normalized string representation.
    /// </summary>
    /// <param name="number">The <see cref="Number"/> to convert.</param>
    /// <returns>The normalized sequence of ASCII digits.</returns>
    public static explicit operator string(Number number)
        => number.Value;
}
