using KernelR.Domain.ValueObjects.Abstraction;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a valid ISO 4217 currency code.
/// </summary>
/// <remarks>
/// <para>
/// The value consists of three uppercase ASCII letters and is validated
/// against the currency codes supported by this type.
/// </para>
/// <para>
/// The code <c>IRT</c> is additionally accepted as a project-specific
/// representation of the Iranian toman. It is not an official ISO 4217
/// currency code.
/// </para>
/// <para>
/// Input values are trimmed and converted to uppercase using invariant
/// casing before validation.
/// </para>
/// <para>
/// The default instance represents an uninitialized currency code and has
/// an empty <see cref="Value"/>.
/// </para>
/// <para>
/// String comparison and search operations use ordinal comparison by
/// default unless a comparison type is explicitly specified.
/// </para>
/// </remarks>
public readonly record struct CurrencyCode :
    IValueObject,
    IParsable<CurrencyCode>,
    ISpanParsable<CurrencyCode>,
    IFormattable,
    ISpanFormattable,
    IComparable<CurrencyCode>
{
    private readonly string? _value;

    /// <summary>
    /// Gets the normalized currency code.
    /// </summary>
    /// <value>
    /// The uppercase three-letter currency code, or an empty string if this
    /// instance is in its default state.
    /// </value>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the number of characters in the currency code.
    /// </summary>
    /// <value>
    /// Three for a valid currency code, or zero for the default instance.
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
    /// <paramref name="index"/> is outside the bounds of the currency code.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Initializes a new instance of the <see cref="CurrencyCode"/> structure.
    /// </summary>
    /// <param name="value">The currency code to normalize and validate.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> does not represent a supported currency code.
    /// </exception>
    public CurrencyCode(string value)
        => _value = CurrencyCodeValidator.NormalizeOrThrow(value);

    private CurrencyCode(string normalizedValue, bool _)
        => _value = normalizedValue;

    /// <summary>
    /// Creates a currency code from a value that has already been validated
    /// and normalized.
    /// </summary>
    /// <param name="normalizedValue">The validated uppercase currency code.</param>
    /// <returns>A new <see cref="CurrencyCode"/> instance.</returns>
    internal static CurrencyCode CreateValidated(string normalizedValue)
        => new(normalizedValue, true);

    #region Parsing

    /// <summary>
    /// Parses a string into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The string containing the currency code.</param>
    /// <returns>The parsed currency code.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a supported currency code.
    /// </exception>
    public static CurrencyCode Parse(string s)
        => CurrencyCodeParse.Parse(s, null);

    /// <summary>
    /// Parses a string into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The string containing the currency code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code parsing is
    /// culture-independent.
    /// </param>
    /// <returns>The parsed currency code.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a supported currency code.
    /// </exception>
    public static CurrencyCode Parse(string s, IFormatProvider? provider)
        => CurrencyCodeParse.Parse(s, provider);

    /// <summary>
    /// Parses a character span into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the currency code.</param>
    /// <returns>The parsed currency code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a supported currency code.
    /// </exception>
    public static CurrencyCode Parse(ReadOnlySpan<char> s)
        => CurrencyCodeParse.Parse(s, null);

    /// <summary>
    /// Parses a character span into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the currency code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code parsing is
    /// culture-independent.
    /// </param>
    /// <returns>The parsed currency code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a supported currency code.
    /// </exception>
    public static CurrencyCode Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => CurrencyCodeParse.Parse(s, provider);

    /// <summary>
    /// Attempts to parse a string into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The string containing the currency code.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed currency code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, out CurrencyCode result)
        => CurrencyCodeParse.TryParse(s, null, out result);

    /// <summary>
    /// Attempts to parse a string into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The string containing the currency code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code parsing is
    /// culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed currency code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out CurrencyCode result)
        => CurrencyCodeParse.TryParse(s, provider, out result);

    /// <summary>
    /// Attempts to parse a character span into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the currency code.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed currency code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, out CurrencyCode result)
        => CurrencyCodeParse.TryParse(s, null, out result);

    /// <summary>
    /// Attempts to parse a character span into a <see cref="CurrencyCode"/>.
    /// </summary>
    /// <param name="s">The character span containing the currency code.</param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code parsing is
    /// culture-independent.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed currency code if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out CurrencyCode result)
        => CurrencyCodeParse.TryParse(s, provider, out result);

    #endregion

    #region Comparison

    /// <summary>
    /// Compares this instance to another <see cref="CurrencyCode"/> using
    /// ordinal string comparison.
    /// </summary>
    /// <param name="other">The currency code to compare with this instance.</param>
    /// <returns>
    /// A value less than zero if this instance precedes
    /// <paramref name="other"/>; zero if they are equal; or a value greater
    /// than zero if this instance follows <paramref name="other"/>.
    /// </returns>
    public int CompareTo(CurrencyCode other)
        => StringOperations.Compare(Value, other.Value);

    /// <summary>
    /// Compares two <see cref="CurrencyCode"/> instances using ordinal
    /// string comparison.
    /// </summary>
    /// <param name="left">The first currency code to compare.</param>
    /// <param name="right">The second currency code to compare.</param>
    /// <returns>
    /// A value less than zero if <paramref name="left"/> precedes
    /// <paramref name="right"/>; zero if they are equal; or a value greater
    /// than zero if <paramref name="left"/> follows <paramref name="right"/>.
    /// </returns>
    public static int Compare(CurrencyCode left, CurrencyCode right)
        => StringOperations.Compare(left.Value, right.Value);

    /// <summary>
    /// Determines whether one <see cref="CurrencyCode"/> is less than another.
    /// </summary>
    /// <param name="left">The first currency code to compare.</param>
    /// <param name="right">The second currency code to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> precedes
    /// <paramref name="right"/> in ordinal order; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator <(CurrencyCode left, CurrencyCode right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="CurrencyCode"/> is greater than another.
    /// </summary>
    /// <param name="left">The first currency code to compare.</param>
    /// <param name="right">The second currency code to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> follows
    /// <paramref name="right"/> in ordinal order; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator >(CurrencyCode left, CurrencyCode right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="CurrencyCode"/> is less than or equal
    /// to another.
    /// </summary>
    /// <param name="left">The first currency code to compare.</param>
    /// <param name="right">The second currency code to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> precedes or equals
    /// <paramref name="right"/> in ordinal order; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator <=(CurrencyCode left, CurrencyCode right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="CurrencyCode"/> is greater than or
    /// equal to another.
    /// </summary>
    /// <param name="left">The first currency code to compare.</param>
    /// <param name="right">The second currency code to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> follows or equals
    /// <paramref name="right"/> in ordinal order; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator >=(CurrencyCode left, CurrencyCode right)
        => left.CompareTo(right) >= 0;

    #endregion

    #region Contains

    /// <summary>
    /// Determines whether the currency code contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the character is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the currency code contains the specified string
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
    /// Determines whether the currency code contains the specified string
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
    /// Determines whether the currency code contains the specified character span.
    /// </summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the span is found using ordinal comparison;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the currency code contains the specified character span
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

    #endregion

    #region StartsWith

    /// <summary>
    /// Determines whether the currency code starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code starts with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code starts with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool StartsWith(string value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code starts with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code starts with the string;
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
    /// Determines whether the currency code starts with the specified character span.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code starts with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code starts with the specified character
    /// span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code starts with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    #endregion

    #region EndsWith

    /// <summary>
    /// Determines whether the currency code ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code ends with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code ends with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool EndsWith(string value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code ends with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code ends with the string;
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
    /// Determines whether the currency code ends with the specified character span.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code ends with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the currency code ends with the specified character
    /// span using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character span to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code ends with the span;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    #endregion

    #region IndexOf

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

    #endregion

    #region LastIndexOf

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

    #endregion

    #region IndexOfAny and LastIndexOfAny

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
    /// Searches for the first occurrence of any character in the specified span.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int IndexOfAny(ReadOnlySpan<char> anyOf)
        => StringOperations.IndexOfAny(Value, anyOf);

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
    /// Searches for the last occurrence of any character in the specified span.
    /// </summary>
    /// <param name="anyOf">The characters to locate.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if no match
    /// is found.
    /// </returns>
    public int LastIndexOfAny(ReadOnlySpan<char> anyOf)
        => StringOperations.LastIndexOfAny(Value, anyOf);

    #endregion

    #region Substring and Slice

    /// <summary>
    /// Retrieves a substring beginning at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// A string containing the characters from
    /// <paramref name="startIndex"/> to the end of the currency code.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Substring(int startIndex)
        => StringOperations.Substring(Value, startIndex);

    /// <summary>
    /// Retrieves a substring of the specified length beginning at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="length">The number of characters to retrieve.</param>
    /// <returns>A string containing the specified substring.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="length"/> is outside
    /// the valid range.
    /// </exception>
    public string Substring(int startIndex, int length)
        => StringOperations.Substring(Value, startIndex, length);

    /// <summary>
    /// Retrieves a substring beginning at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// A string containing the characters from
    /// <paramref name="startIndex"/> to the end of the currency code.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Slice(int startIndex)
        => StringOperations.Slice(Value, startIndex);

    /// <summary>
    /// Retrieves a substring of the specified length beginning at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="length">The number of characters to retrieve.</param>
    /// <returns>A string containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="length"/> is outside
    /// the valid range.
    /// </exception>
    public string Slice(int startIndex, int length)
        => StringOperations.Slice(Value, startIndex, length);

    #endregion

    #region Padding

    /// <summary>
    /// Returns a string left-padded with spaces to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>
    /// A string that is right-aligned and padded with spaces when necessary.
    /// </returns>
    public string PadLeft(int totalWidth)
        => StringOperations.PadLeft(Value, totalWidth);

    /// <summary>
    /// Returns a string left-padded with the specified character to the
    /// specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingCharacter">The character used for padding.</param>
    /// <returns>
    /// A string that is right-aligned and padded with
    /// <paramref name="paddingCharacter"/> when necessary.
    /// </returns>
    public string PadLeft(int totalWidth, char paddingCharacter)
        => StringOperations.PadLeft(Value, totalWidth, paddingCharacter);

    /// <summary>
    /// Returns a string right-padded with spaces to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>
    /// A string that is left-aligned and padded with spaces when necessary.
    /// </returns>
    public string PadRight(int totalWidth)
        => StringOperations.PadRight(Value, totalWidth);

    /// <summary>
    /// Returns a string right-padded with the specified character to the
    /// specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingCharacter">The character used for padding.</param>
    /// <returns>
    /// A string that is left-aligned and padded with
    /// <paramref name="paddingCharacter"/> when necessary.
    /// </returns>
    public string PadRight(int totalWidth, char paddingCharacter)
        => StringOperations.PadRight(Value, totalWidth, paddingCharacter);

    #endregion

    #region Trimming

    /// <summary>
    /// Removes all leading and trailing white-space characters from the currency code.
    /// </summary>
    /// <returns>
    /// A string containing the characters that remain after white-space
    /// characters are removed.
    /// </returns>
    public string Trim()
        => StringOperations.Trim(Value);

    /// <summary>
    /// Removes all leading and trailing occurrences of the specified characters.
    /// </summary>
    /// <param name="trimCharacters">
    /// An array of characters to remove, or <see langword="null"/> to remove
    /// white-space characters.
    /// </param>
    /// <returns>
    /// A string containing the characters that remain after the specified
    /// characters are removed.
    /// </returns>
    public string Trim(char[]? trimCharacters)
        => StringOperations.Trim(Value, trimCharacters);

    /// <summary>
    /// Removes all leading white-space characters from the currency code.
    /// </summary>
    /// <returns>
    /// A string containing the characters that remain after leading
    /// white-space characters are removed.
    /// </returns>
    public string TrimStart()
        => StringOperations.TrimStart(Value);

    /// <summary>
    /// Removes all leading occurrences of the specified characters.
    /// </summary>
    /// <param name="trimCharacters">
    /// An array of characters to remove, or <see langword="null"/> to remove
    /// white-space characters.
    /// </param>
    /// <returns>
    /// A string containing the characters that remain after leading
    /// occurrences of the specified characters are removed.
    /// </returns>
    public string TrimStart(char[]? trimCharacters)
        => StringOperations.TrimStart(Value, trimCharacters);

    /// <summary>
    /// Removes all trailing white-space characters from the currency code.
    /// </summary>
    /// <returns>
    /// A string containing the characters that remain after trailing
    /// white-space characters are removed.
    /// </returns>
    public string TrimEnd()
        => StringOperations.TrimEnd(Value);

    /// <summary>
    /// Removes all trailing occurrences of the specified characters.
    /// </summary>
    /// <param name="trimCharacters">
    /// An array of characters to remove, or <see langword="null"/> to remove
    /// white-space characters.
    /// </param>
    /// <returns>
    /// A string containing the characters that remain after trailing
    /// occurrences of the specified characters are removed.
    /// </returns>
    public string TrimEnd(char[]? trimCharacters)
        => StringOperations.TrimEnd(Value, trimCharacters);

    #endregion

    #region Replace

    /// <summary>
    /// Replaces all occurrences of the specified character with another character.
    /// </summary>
    /// <param name="oldCharacter">The character to replace.</param>
    /// <param name="newCharacter">The replacement character.</param>
    /// <returns>
    /// A string in which each occurrence of <paramref name="oldCharacter"/>
    /// is replaced with <paramref name="newCharacter"/>.
    /// </returns>
    public string Replace(char oldCharacter, char newCharacter)
        => StringOperations.Replace(Value, oldCharacter, newCharacter);

    /// <summary>
    /// Replaces all occurrences of the specified string with another string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">
    /// The replacement string, or <see langword="null"/> to remove
    /// <paramref name="oldValue"/>.
    /// </param>
    /// <returns>
    /// A string in which occurrences of <paramref name="oldValue"/> are
    /// replaced with <paramref name="newValue"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="oldValue"/> is <see langword="null"/>.
    /// </exception>
    public string Replace(string oldValue, string? newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Replaces all occurrences of the specified string with another string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">
    /// The replacement string, or <see langword="null"/> to remove
    /// <paramref name="oldValue"/>.
    /// </param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// A string in which occurrences of <paramref name="oldValue"/> are
    /// replaced with <paramref name="newValue"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="oldValue"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="comparisonType"/> is not a valid
    /// <see cref="StringComparison"/> value.
    /// </exception>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType)
        => StringOperations.Replace(Value, oldValue, newValue, comparisonType);

    #endregion

    #region Insert and Remove

    /// <summary>
    /// Inserts the specified string at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based insertion index.</param>
    /// <param name="value">The string to insert.</param>
    /// <returns>A new string containing the inserted characters.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Insert(int startIndex, string value)
        => StringOperations.Insert(Value, startIndex, value);

    /// <summary>
    /// Removes all characters from the specified index to the end of the string.
    /// </summary>
    /// <param name="startIndex">The zero-based index at which removal begins.</param>
    /// <returns>A string with the specified trailing portion removed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Remove(int startIndex)
        => StringOperations.Remove(Value, startIndex);

    /// <summary>
    /// Removes the specified number of characters beginning at the specified index.
    /// </summary>
    /// <param name="startIndex">The zero-based index at which removal begins.</param>
    /// <param name="count">The number of characters to remove.</param>
    /// <returns>A string with the specified characters removed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="count"/> is outside
    /// the valid range.
    /// </exception>
    public string Remove(int startIndex, int count)
        => StringOperations.Remove(Value, startIndex, count);

    #endregion

    #region Character Conversion

    /// <summary>
    /// Copies the characters in the currency code to a new character array.
    /// </summary>
    /// <returns>A character array containing the currency code.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Copies the specified portion of the currency code to a new character array.
    /// </summary>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A character array containing the specified portion.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> or <paramref name="length"/> is outside
    /// the valid range.
    /// </exception>
    public char[] ToCharArray(int startIndex, int length)
        => StringOperations.ToCharArray(Value, startIndex, length);

    /// <summary>
    /// Converts the currency code to lowercase using invariant casing rules.
    /// </summary>
    /// <returns>A lowercase string representing the currency code.</returns>
    public string ToLowerInvariant()
        => StringOperations.ToLowerInvariant(Value);

    /// <summary>
    /// Converts the currency code to uppercase using invariant casing rules.
    /// </summary>
    /// <returns>An uppercase string representing the currency code.</returns>
    public string ToUpperInvariant()
        => StringOperations.ToUpperInvariant(Value);

    #endregion

    #region Copy

    /// <summary>
    /// Attempts to copy the currency code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns>
    /// <see langword="true"/> if the currency code was copied successfully;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Copies the currency code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException">
    /// The destination is shorter than the currency code.
    /// </exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Copies a specified number of characters from this currency code to
    /// a character array.
    /// </summary>
    /// <param name="sourceIndex">
    /// The zero-based index in this currency code at which copying begins.
    /// </param>
    /// <param name="destination">
    /// The character array that receives the copied characters.
    /// </param>
    /// <param name="destinationIndex">
    /// The zero-based index in <paramref name="destination"/> at which
    /// copying begins.
    /// </param>
    /// <param name="count">The number of characters to copy.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="destination"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// One or more supplied indices or <paramref name="count"/> are outside
    /// the valid range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The specified ranges overlap invalid bounds in the source or destination.
    /// </exception>
    public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
        => StringOperations.CopyTo(Value, sourceIndex, destination, destinationIndex, count);

    #endregion

    #region Span

    /// <summary>
    /// Returns a read-only span over the currency code.
    /// </summary>
    /// <returns>A read-only span containing the currency code.</returns>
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
    /// The specified range is outside the bounds of the currency code.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    #endregion

    #region Memory

    /// <summary>
    /// Returns a read-only memory representation of the currency code.
    /// </summary>
    /// <returns>A read-only memory region containing the currency code.</returns>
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
    /// The specified range is outside the bounds of the currency code.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    #endregion

    #region Formatting

    /// <summary>
    /// Returns the normalized currency code.
    /// </summary>
    /// <returns>
    /// The uppercase currency code, or an empty string if this instance is
    /// in its default state.
    /// </returns>
    public override string ToString()
        => CurrencyCodeFormat.Format(Value, null, null);

    /// <summary>
    /// Formats the currency code using the specified format.
    /// </summary>
    /// <param name="format">
    /// The format string. An empty or <see langword="null"/> format, or
    /// <c>G</c>, produces the normalized currency code.
    /// </param>
    /// <param name="formatProvider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code formatting is
    /// culture-independent.
    /// </param>
    /// <returns>The formatted currency code.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format.
    /// </exception>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => CurrencyCodeFormat.Format(Value, format, formatProvider);

    /// <summary>
    /// Attempts to format the currency code into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters written.
    /// </param>
    /// <param name="format">
    /// The format to use. An empty format or <c>G</c> produces the normalized
    /// currency code.
    /// </param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information.
    /// This parameter is ignored because currency-code formatting is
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
        => CurrencyCodeFormat.TryFormat(Value, destination, out charsWritten, format, provider);

    #endregion

    /// <summary>
    /// Converts a <see cref="CurrencyCode"/> to its string representation.
    /// </summary>
    /// <param name="currencyCode">The currency code to convert.</param>
    /// <returns>
    /// The normalized currency code, or an empty string if the instance is
    /// in its default state.
    /// </returns>
    public static explicit operator string(CurrencyCode currencyCode)
        => currencyCode.ToString();
}
