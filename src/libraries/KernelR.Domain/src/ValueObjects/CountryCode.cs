using KernelR.Domain.ValueObjects.Abstraction;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a country code consisting of two uppercase ASCII letters
/// conforming to the ISO 3166-1 alpha-2 format.
/// </summary>
/// <remarks>
/// <para>
/// Input values are trimmed and converted to uppercase using invariant
/// casing before validation.
/// </para>
/// <para>
/// The default instance represents an uninitialized country code and has
/// an empty <see cref="Value"/>.
/// </para>
/// <para>
/// String comparison and search operations use ordinal comparison by
/// default unless a comparison type is explicitly specified.
/// </para>
/// </remarks>
public readonly record struct CountryCode :
    IValueObject,
    IParsable<CountryCode>,
    ISpanParsable<CountryCode>,
    IFormattable,
    ISpanFormattable
{
    private readonly string? _value;

    /// <summary>
    /// Gets the normalized country code.
    /// </summary>
    /// <value>
    /// The uppercase two-letter country code, or an empty string if this
    /// instance is in its default state.
    /// </value>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the number of characters in the country code.
    /// </summary>
    /// <value>
    /// Two for a valid country code, or zero for the default instance.
    /// </value>
    public int Length => Value.Length;

    /// <summary>
    /// Gets a value indicating whether this instance contains no characters.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if this instance is empty; otherwise,
    /// <see langword="false"/>.
    /// </value>
    public bool IsEmpty => Length == 0;

    /// <summary>
    /// Gets a value indicating whether this instance is the default value.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if this instance has not been initialized;
    /// otherwise, <see langword="false"/>.
    /// </value>
    public bool IsDefault => _value is null;

    /// <summary>
    /// Gets the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character.</param>
    /// <returns>The character at the specified index.</returns>
    /// <exception cref="IndexOutOfRangeException">
    /// <paramref name="index"/> is outside the bounds of the country code.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Initializes a new instance of the <see cref="CountryCode"/> structure.
    /// </summary>
    /// <param name="value">The country code to normalize and validate.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is empty, consists only of white-space
    /// characters, or does not represent a valid country code.
    /// </exception>
    public CountryCode(string value)
        => _value = CountryCodeValidator.NormalizeOrThrow(value);

    private CountryCode(string value, bool _)
        => _value = value;

    /// <summary>
    /// Creates a country code from a value that has already been validated
    /// and normalized.
    /// </summary>
    /// <param name="value">The validated uppercase country code.</param>
    /// <returns>A new <see cref="CountryCode"/> instance.</returns>
    internal static CountryCode CreateValidated(string value)
        => new(value, true);

    /// <summary>
    /// Parses a string into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The string containing the country code.</param>
    /// <returns>The parsed country code.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid country code.
    /// </exception>
    public static CountryCode Parse(string s)
        => CountryCodeParse.Parse(s, null);

    /// <summary>
    /// Parses a string into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The string containing the country code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code parsing is
    /// culture-independent.
    /// </param>
    /// <returns>The parsed country code.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid country code.
    /// </exception>
    public static CountryCode Parse(string s, IFormatProvider? provider)
        => CountryCodeParse.Parse(s, provider);

    /// <summary>
    /// Parses a character span into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the country code.</param>
    /// <returns>The parsed country code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid country code.
    /// </exception>
    public static CountryCode Parse(ReadOnlySpan<char> s)
        => CountryCodeParse.Parse(s, null);

    /// <summary>
    /// Parses a character span into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the country code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code parsing is
    /// culture-independent.
    /// </param>
    /// <returns>The parsed country code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid country code.
    /// </exception>
    public static CountryCode Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => CountryCodeParse.Parse(s, provider);

    /// <summary>
    /// Attempts to parse a string into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The string containing the country code.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed country code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, out CountryCode result)
        => CountryCodeParse.TryParse(s, out result);

    /// <summary>
    /// Attempts to parse a string into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The string containing the country code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code parsing is
    /// culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed country code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out CountryCode result)
        => CountryCodeParse.TryParse(s, provider, out result);

    /// <summary>
    /// Attempts to parse a character span into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the country code.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed country code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, out CountryCode result)
        => CountryCodeParse.TryParse(s, out result);

    /// <summary>
    /// Attempts to parse a character span into a <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the country code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code parsing is
    /// culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed country code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out CountryCode result)
        => CountryCodeParse.TryParse(s, provider, out result);

    /// <summary>
    /// Determines whether the specified string represents a valid country code.
    /// </summary>
    /// <param name="value">The string to validate.</param>
    /// <returns>
    /// <see langword="true"/> if the string represents a valid country code;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(string? value)
        => CountryCodeParse.IsValid(value);

    /// <summary>
    /// Determines whether the specified character span represents a valid
    /// country code.
    /// </summary>
    /// <param name="value">The character span to validate.</param>
    /// <returns>
    /// <see langword="true"/> if the span represents a valid country code;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> value)
        => CountryCodeParse.IsValid(value);

    /// <summary>
    /// Determines whether the country code contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the character is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the country code contains the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the string is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool Contains(string value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the country code contains the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the string is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid
    /// <see cref="StringComparison"/> value.
    /// </exception>
    public bool Contains(string value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the country code contains the specified character span.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the span is found using ordinal comparison;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the country code contains the specified character span
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the span is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the country code starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code starts with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the country code starts with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool StartsWith(string value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the country code starts with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the country code starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid
    /// <see cref="StringComparison"/> value.
    /// </exception>
    public bool StartsWith(string value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the country code starts with the specified character span.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code starts with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the country code starts with the specified character
    /// span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the country code starts with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the country code ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code ends with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the country code ends with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool EndsWith(string value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the country code ends with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the country code ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid
    /// <see cref="StringComparison"/> value.
    /// </exception>
    public bool EndsWith(string value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the country code ends with the specified character span.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the country code ends with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the country code ends with the specified character
    /// span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the country code ends with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the specified character starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOf(char value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches for the specified character within the specified range.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the valid range.
    /// </exception>
    public int IndexOf(char value, int startIndex, int count)
        => StringOperations.IndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the first occurrence of the specified string using ordinal
    /// comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOf(string value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the first occurrence of the specified string using the
    /// specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid
    /// <see cref="StringComparison"/> value.
    /// </exception>
    public int IndexOf(string value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the specified string starting at the specified index.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOf(string value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches for the specified string starting at the specified index
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(string value, int startIndex, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, startIndex, comparisonType);

    /// <summary>
    /// Searches for the specified string within the specified range.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(string value, int startIndex, int count)
        => StringOperations.IndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the specified string within the specified range using
    /// the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, startIndex, count, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of the specified character span.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(ReadOnlySpan<char> value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the first occurrence of the specified character span
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if not found.
    /// </returns>
    public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches backward for the specified character starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(char value, int startIndex)
        => StringOperations.LastIndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches backward for the specified character within the specified range.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(char value, int startIndex, int count)
        => StringOperations.LastIndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the last occurrence of the specified string using ordinal
    /// comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOf(string value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified string using the
    /// specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(string value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches backward for the specified string starting at the specified index.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(string value, int startIndex)
        => StringOperations.LastIndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches backward for the specified string starting at the specified index
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(string value, int startIndex, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, startIndex, comparisonType);

    /// <summary>
    /// Searches backward for the specified string within the specified range.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(string value, int startIndex, int count)
        => StringOperations.LastIndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches backward for the specified string within the specified range
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, startIndex, count, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified character span.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(ReadOnlySpan<char> value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified character span
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if not found.
    /// </returns>
    public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if no match
    /// is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOfAny(char[] anyOf)
        => StringOperations.IndexOfAny(Value, anyOf);

    /// <summary>
    /// Searches for any character in the specified array starting at the
    /// specified index.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int IndexOfAny(char[] anyOf, int startIndex)
        => StringOperations.IndexOfAny(Value, anyOf, startIndex);

    /// <summary>
    /// Searches for any character in the specified array within the specified range.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int IndexOfAny(char[] anyOf, int startIndex, int count)
        => StringOperations.IndexOfAny(Value, anyOf, startIndex, count);

    /// <summary>
    /// Searches for the last occurrence of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if no match
    /// is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf)
        => StringOperations.LastIndexOfAny(Value, anyOf);

    /// <summary>
    /// Searches backward for any character in the specified array starting
    /// at the specified index.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int LastIndexOfAny(char[] anyOf, int startIndex)
        => StringOperations.LastIndexOfAny(Value, anyOf, startIndex);

    /// <summary>
    /// Searches backward for any character in the specified array within the
    /// specified range.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
        => StringOperations.LastIndexOfAny(Value, anyOf, startIndex, count);

    /// <summary>
    /// Copies the country code characters into a new character array.
    /// </summary>
    /// <returns>A new character array containing the country code.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Attempts to copy the country code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns>
    /// <see langword="true"/> if the country code was copied successfully;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Copies the country code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException">
    /// The destination is shorter than the country code.
    /// </exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Returns a read-only span over the country code.
    /// </summary>
    /// <returns>A read-only span containing the country code.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>
    /// Returns a read-only span beginning at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only span containing the remaining characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>
    /// Returns a read-only span representing the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only span containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the country code.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>
    /// Returns a read-only memory representation of the country code.
    /// </summary>
    /// <returns>A read-only memory region containing the country code.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>
    /// Returns a read-only memory region beginning at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only memory region containing the remaining characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>
    /// Returns a read-only memory region representing the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only memory region containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the country code.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    /// <summary>
    /// Returns the normalized country code.
    /// </summary>
    /// <returns>
    /// The uppercase country code, or an empty string if this instance is
    /// in its default state.
    /// </returns>
    public override string ToString()
        => CountryCodeFormat.Format(Value);

    /// <summary>
    /// Formats the country code using the specified format.
    /// </summary>
    /// <param name="format">
    /// The format string. An empty or <see langword="null"/> format, or
    /// <c>G</c>, produces the normalized country code.
    /// </param>
    /// <param name="formatProvider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code formatting is
    /// culture-independent.
    /// </param>
    /// <returns>The formatted country code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format.
    /// </exception>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => CountryCodeFormat.Format(Value, format);

    /// <summary>
    /// Attempts to format the country code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters written.
    /// </param>
    /// <param name="format">
    /// The format to use. An empty format or <c>G</c> produces the normalized
    /// country code.
    /// </param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because country-code formatting is
    /// culture-independent.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if formatting succeeds; otherwise,
    /// <see langword="false"/> if the destination is too small.
    /// </returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format.
    /// </exception>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => CountryCodeFormat.TryFormat(Value, destination, out charsWritten, format);

    /// <summary>
    /// Converts a <see cref="CountryCode"/> to its string representation.
    /// </summary>
    /// <param name="countryCode">The country code to convert.</param>
    /// <returns>
    /// The normalized country code, or an empty string if the instance is
    /// in its default state.
    /// </returns>
    public static explicit operator string(CountryCode countryCode)
        => countryCode.ToString();
}
