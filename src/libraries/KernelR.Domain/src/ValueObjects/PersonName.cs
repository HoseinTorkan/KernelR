
using KernelR.Domain.ValueObjects.Abstraction;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a person's complete name.
/// </summary>
/// <remarks>
/// <para>
/// The name is normalized when the instance is created. Leading and trailing
/// whitespace is removed, and consecutive whitespace characters are
/// replaced with a single space.
/// </para>
/// <para>
/// The original letter casing is preserved. This type represents the complete
/// name and does not attempt to identify individual name parts.
/// </para>
/// <para>
/// String-based search operations use ordinal comparison unless a comparison
/// type is specified.
/// </para>
/// </remarks>
public readonly record struct PersonName :
    IValueObject,
    IParsable<PersonName>,
    ISpanParsable<PersonName>,
    IFormattable,
    ISpanFormattable,
    IEnumerable<char>,
    IComparable<PersonName>
{
    private readonly string? _value;

    /// <summary>Gets the normalized complete name.</summary>
    /// <value>The normalized name, or <see cref="string.Empty"/> for the default instance.</value>
    public string Value => _value ?? string.Empty;

    /// <summary>Gets the length of the name.</summary>
    /// <value>The number of UTF-16 code units in the name.</value>
    public int Length => Value.Length;

    /// <summary>Gets a value indicating whether the name is empty.</summary>
    /// <value><see langword="true"/> if the name is empty; otherwise, <see langword="false"/>.</value>
    public bool IsEmpty => Length == 0;

    /// <summary>Gets the character at the specified index.</summary>
    /// <param name="index">The zero-based index of the character.</param>
    /// <value>The UTF-16 code unit at <paramref name="index"/>.</value>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the bounds of the name.</exception>
    public char this[int index] => Value[index];

    /// <summary>Initializes a new instance of the <see cref="PersonName"/> structure.</summary>
    /// <param name="value">The complete name to validate and normalize.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> does not represent a valid person name.</exception>
    public PersonName(string value)
        => _value = PersonNameValidator.NormalizeOrThrow(value);

    /// <summary>Initializes a new instance of the <see cref="PersonName"/> structure from a given name and a family name.</summary>
    /// <param name="firstName">The given name to validate and normalize.</param>
    /// <param name="lastName">The family name to validate and normalize.</param>
    /// <exception cref="ArgumentNullException"><paramref name="firstName"/> or <paramref name="lastName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Either name is invalid, or the combined name exceeds the permitted length.</exception>
    public PersonName(string firstName, string lastName)
    {
        string normalizedFirstName = PersonNameValidator.NormalizePartOrThrow(firstName);

        string normalizedLastName = PersonNameValidator.NormalizePartOrThrow(lastName);

        _value = PersonNameValidator.NormalizeOrThrow(
            string.Concat(normalizedFirstName, " ", normalizedLastName));
    }

    private PersonName(string normalizedValue, bool validated)
    => _value = normalizedValue;

    /// <summary>Creates an instance from a value that has already been validated and normalized.</summary>
    /// <param name="normalizedValue">The validated and normalized complete name.</param>
    /// <returns>A <see cref="PersonName"/> instance containing <paramref name="normalizedValue"/>.</returns>
    internal static PersonName CreateValidated(string normalizedValue)
        => new(normalizedValue, true);

    #region StringOperations

    /// <summary>Determines whether the name contains the specified character.</summary>
    /// <param name="value">The character to locate.</param>
    /// <returns><see langword="true"/> if the character occurs in the name; otherwise, <see langword="false"/>.</returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>Determines whether the name contains the specified string using ordinal comparison.</summary>
    /// <param name="value">The string to locate.</param>
    /// <returns><see langword="true"/> if the string occurs in the name; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public bool Contains(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.Contains(Value, value);
    }

    /// <summary>Determines whether the name contains the specified string using the specified comparison rules.</summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the string occurs in the name; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool Contains(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.Contains(Value, value, comparisonType);
    }

    /// <summary>Determines whether the name contains the specified character span using ordinal comparison.</summary>
    /// <param name="value">The character span to locate.</param>
    /// <returns><see langword="true"/> if the span occurs in the name; otherwise, <see langword="false"/>.</returns>
    public bool Contains(ReadOnlySpan<char> value)
        => StringOperations.Contains(Value, value, StringComparison.Ordinal);

    /// <summary>Determines whether the name contains the specified character span using the specified comparison rules.</summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the span occurs in the name; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>Determines whether the name starts with the specified value.</summary>
    /// <param name="value">The character to test at the beginning of the name.</param>
    /// <returns><see langword="true"/> if the name starts with the specified value; otherwise, <see langword="false"/>.</returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>Determines whether the name starts with the specified value.</summary>
    /// <param name="value">The string to compare with the beginning of the name. Comparison is ordinal.</param>
    /// <returns><see langword="true"/> if the name starts with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public bool StartsWith(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.StartsWith(Value, value);
    }

    /// <summary>Determines whether the name starts with the specified value.</summary>
    /// <param name="value">The string to compare with the beginning of the name.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the name starts with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool StartsWith(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.StartsWith(Value, value, comparisonType);
    }

    /// <summary>Determines whether the name starts with the specified value.</summary>
    /// <param name="value">The character span to compare with the beginning of the name. Comparison is ordinal.</param>
    /// <returns><see langword="true"/> if the name starts with the specified value; otherwise, <see langword="false"/>.</returns>
    public bool StartsWith(ReadOnlySpan<char> value)
        => StringOperations.StartsWith(Value, value, StringComparison.Ordinal);

    /// <summary>Determines whether the name starts with the specified value.</summary>
    /// <param name="value">The character span to compare with the beginning of the name.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the name starts with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>Determines whether the name ends with the specified value.</summary>
    /// <param name="value">The character to test at the end of the name.</param>
    /// <returns><see langword="true"/> if the name ends with the specified value; otherwise, <see langword="false"/>.</returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>Determines whether the name ends with the specified value.</summary>
    /// <param name="value">The string to compare with the end of the name. Comparison is ordinal.</param>
    /// <returns><see langword="true"/> if the name ends with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public bool EndsWith(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.EndsWith(Value, value);
    }

    /// <summary>Determines whether the name ends with the specified value.</summary>
    /// <param name="value">The string to compare with the end of the name.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the name ends with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool EndsWith(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.EndsWith(Value, value, comparisonType);
    }

    /// <summary>Determines whether the name ends with the specified value.</summary>
    /// <param name="value">The character span to compare with the end of the name. Comparison is ordinal.</param>
    /// <returns><see langword="true"/> if the name ends with the specified value; otherwise, <see langword="false"/>.</returns>
    public bool EndsWith(ReadOnlySpan<char> value)
        => StringOperations.EndsWith(Value, value, StringComparison.Ordinal);

    /// <summary>Determines whether the name ends with the specified value.</summary>
    /// <param name="value">The character span to compare with the end of the name.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns><see langword="true"/> if the name ends with the specified value; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based position at which the forward search starts.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is outside the valid range.</exception>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(char value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The string to locate. Comparison is ordinal.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value);
    }

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.IndexOf(Value, value, comparisonType);
    }

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The character span to locate. Comparison is ordinal.</param>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(ReadOnlySpan<char> value)
        => StringOperations.IndexOf(Value, value, StringComparison.Ordinal);

    /// <summary>Reports the zero-based index of the first occurrence of the specified value.</summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    /// <returns>The zero-based index of the first occurrence of the specified value, or -1 if it is not found.</returns>
    public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based position at which the backward search starts.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is outside the valid range.</exception>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(char value, int startIndex)
        => StringOperations.LastIndexOf(Value, value, startIndex);

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The string to locate. Comparison is ordinal.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value);
    }

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(string value, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return StringOperations.LastIndexOf(Value, value, comparisonType);
    }

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The character span to locate. Comparison is ordinal.</param>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(ReadOnlySpan<char> value)
        => StringOperations.LastIndexOf(Value, value, StringComparison.Ordinal);

    /// <summary>Reports the zero-based index of the last occurrence of the specified value.</summary>
    /// <param name="value">The character span to locate.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a valid <see cref="StringComparison"/> value.</exception>
    /// <returns>The zero-based index of the last occurrence of the specified value, or -1 if it is not found.</returns>
    public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>Retrieves a substring from this name.</summary>
    /// <param name="startIndex">The zero-based starting position of the substring.</param>
    /// <returns>The substring that begins at <paramref name="startIndex"/> and continues to the end of the name.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is outside the valid range.</exception>
    public string Substring(int startIndex)
        => StringOperations.Substring(Value, startIndex);

    /// <summary>Retrieves a substring from this name.</summary>
    /// <param name="startIndex">The zero-based starting position of the substring.</param>
    /// <param name="length">The number of characters in the substring.</param>
    /// <returns>A string containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The specified range is outside the bounds of the name.</exception>
    public string Substring(int startIndex, int length)
        => StringOperations.Substring(Value, startIndex, length);

    /// <summary>Replaces all occurrences of a specified character with another character.</summary>
    /// <param name="oldChar">The character to replace.</param>
    /// <param name="newChar">The replacement character.</param>
    /// <returns>A new string with the replacements applied.</returns>
    public string Replace(char oldChar, char newChar)
        => StringOperations.Replace(Value, oldChar, newChar);

    /// <summary>Replaces all occurrences of a specified string using ordinal comparison.</summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string, or <see langword="null"/> to remove occurrences of <paramref name="oldValue"/>.</param>
    /// <returns>A new string with the replacements applied.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="oldValue"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="oldValue"/> is empty.</exception>
    public string Replace(string oldValue, string? newValue)
    {
        ArgumentNullException.ThrowIfNull(oldValue);
        return StringOperations.Replace(Value, oldValue, newValue);
    }

    /// <summary>Replaces all occurrences of a specified string using the specified comparison rules.</summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string, or <see langword="null"/> to remove occurrences of <paramref name="oldValue"/>.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the comparison rules.</param>
    /// <returns>A new string with the replacements applied.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="oldValue"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="oldValue"/> is empty or <paramref name="comparisonType"/> is invalid.</exception>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(oldValue);
        return StringOperations.Replace(Value, oldValue, newValue, comparisonType);
    }

    /// <summary>Pads the name on the left to a specified total width using spaces.</summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>A right-aligned string padded with spaces.</returns>
    public string PadLeft(int totalWidth)
        => StringOperations.PadLeft(Value, totalWidth);

    /// <summary>Pads the name on the left to a specified total width using a specified character.</summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingChar">The character used to pad the left side.</param>
    /// <returns>A right-aligned string padded with <paramref name="paddingChar"/>.</returns>
    public string PadLeft(int totalWidth, char paddingChar)
        => StringOperations.PadLeft(Value, totalWidth, paddingChar);

    /// <summary>Pads the name on the right to a specified total width using spaces.</summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>A left-aligned string padded with spaces.</returns>
    public string PadRight(int totalWidth)
        => StringOperations.PadRight(Value, totalWidth);

    /// <summary>Pads the name on the right to a specified total width using a specified character.</summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingChar">The character used to pad the right side.</param>
    /// <returns>A left-aligned string padded with <paramref name="paddingChar"/>.</returns>
    public string PadRight(int totalWidth, char paddingChar)
        => StringOperations.PadRight(Value, totalWidth, paddingChar);

    /// <summary>Removes all leading and trailing whitespace characters.</summary>
    /// <returns>A string with leading and trailing whitespace removed.</returns>
    public string Trim()
        => StringOperations.Trim(Value);

    /// <summary>Removes all leading and trailing occurrences of the specified character.</summary>
    /// <param name="trimChar">The character to remove.</param>
    /// <returns>A string with leading and trailing occurrences of <paramref name="trimChar"/> removed.</returns>
    public string Trim(char trimChar)
        => StringOperations.Trim(Value, [trimChar]);

    /// <summary>Removes all leading and trailing occurrences of the specified characters.</summary>
    /// <param name="trimChars">An array of characters to remove. If the array is <see langword="null"/> or empty, whitespace characters are removed.</param>
    /// <returns>A string with the specified leading and trailing characters removed.</returns>
    public string Trim(params char[]? trimChars)
        => trimChars is null
            ? StringOperations.Trim(Value)
            : StringOperations.Trim(Value, trimChars);

    /// <summary>Removes all leading whitespace characters.</summary>
    /// <returns>A string with leading whitespace removed.</returns>
    public string TrimStart()
        => StringOperations.TrimStart(Value);

    /// <summary>Removes all leading occurrences of the specified character.</summary>
    /// <param name="trimChar">The character to remove.</param>
    /// <returns>A string with leading occurrences of <paramref name="trimChar"/> removed.</returns>
    public string TrimStart(char trimChar)
        => StringOperations.TrimStart(Value, [trimChar]);

    /// <summary>Removes all leading occurrences of the specified characters.</summary>
    /// <param name="trimChars">An array of characters to remove. If the array is <see langword="null"/> or empty, whitespace characters are removed.</param>
    /// <returns>A string with the specified leading characters removed.</returns>
    public string TrimStart(params char[]? trimChars)
        => trimChars is null
            ? StringOperations.TrimStart(Value)
            : StringOperations.TrimStart(Value, trimChars);

    /// <summary>Removes all trailing whitespace characters.</summary>
    /// <returns>A string with trailing whitespace removed.</returns>
    public string TrimEnd()
        => StringOperations.TrimEnd(Value);

    /// <summary>Removes all trailing occurrences of the specified character.</summary>
    /// <param name="trimChar">The character to remove.</param>
    /// <returns>A string with trailing occurrences of <paramref name="trimChar"/> removed.</returns>
    public string TrimEnd(char trimChar)
        => StringOperations.TrimEnd(Value, [trimChar]);

    /// <summary>Removes all trailing occurrences of the specified characters.</summary>
    /// <param name="trimChars">An array of characters to remove. If the array is <see langword="null"/> or empty, whitespace characters are removed.</param>
    /// <returns>A string with the specified trailing characters removed.</returns>
    public string TrimEnd(params char[]? trimChars)
        => trimChars is null
            ? StringOperations.TrimEnd(Value)
            : StringOperations.TrimEnd(Value, trimChars);

    /// <summary>Copies the characters of the name into a new character array.</summary>
    /// <returns>A character array containing the characters of the name.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>Copies a range of characters from the name into a new character array.</summary>
    /// <param name="startIndex">The zero-based starting position of the range to copy.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A character array containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The specified range is outside the bounds of the name.</exception>
    public char[] ToCharArray(int startIndex, int length)
        => StringOperations.ToCharArray(Value, startIndex, length);

    /// <summary>Attempts to copy the characters of the name into the specified destination span.</summary>
    /// <param name="destination">The destination span into which the characters are copied.</param>
    /// <returns><see langword="true"/> if the characters were copied; otherwise, <see langword="false"/>.</returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>Copies the characters of the name into the specified destination span.</summary>
    /// <param name="destination">The destination span into which the characters are copied.</param>
    /// <exception cref="ArgumentException">The destination span is shorter than the name.</exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>Copies a specified number of characters from the name into a destination array.</summary>
    /// <param name="sourceIndex">The zero-based index in the name at which copying begins.</param>
    /// <param name="destination">The array that receives the copied characters.</param>
    /// <param name="destinationIndex">The zero-based index in <paramref name="destination"/> at which copying begins.</param>
    /// <param name="count">The number of characters to copy.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An index or <paramref name="count"/> is outside the valid range.</exception>
    /// <exception cref="ArgumentException">The requested source range or destination range is invalid.</exception>
    public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
    {
        ArgumentNullException.ThrowIfNull(destination);
        StringOperations.CopyTo(Value, sourceIndex, destination, destinationIndex, count);
    }

    /// <summary>Returns a read-only span over the name.</summary>
    /// <returns>A read-only span that represents the name.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>Returns a read-only span that starts at the specified character position.</summary>
    /// <param name="start">The zero-based starting position of the span.</param>
    /// <returns>A read-only span that begins at <paramref name="start"/> and extends to the end of the name.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside the valid range.</exception>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>Returns a read-only span over the specified range.</summary>
    /// <param name="start">The zero-based starting position of the span.</param>
    /// <param name="length">The number of characters in the span.</param>
    /// <returns>A read-only span over the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The specified range is outside the bounds of the name.</exception>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>Returns read-only memory over the name.</summary>
    /// <returns>A read-only memory region that represents the name.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>Returns read-only memory that starts at the specified character position.</summary>
    /// <param name="start">The zero-based starting position of the memory region.</param>
    /// <returns>A read-only memory region that begins at <paramref name="start"/> and extends to the end of the name.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside the valid range.</exception>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>Returns read-only memory over the specified range.</summary>
    /// <param name="start">The zero-based starting position of the memory region.</param>
    /// <param name="length">The number of characters in the memory region.</param>
    /// <returns>A read-only memory region over the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The specified range is outside the bounds of the name.</exception>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    #endregion

    #region Enumerator

    /// <summary>Returns an enumerator that iterates through the characters of the name.</summary>
    /// <returns>An enumerator that can be used to iterate through the characters of the name.</returns>
    public IEnumerator<char> GetEnumerator()
        => ((IEnumerable<char>)Value).GetEnumerator();

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    #endregion

    #region Parse

    /// <inheritdoc/>
    public static PersonName Parse(string s, IFormatProvider? provider)
        => PersonNameParse.Parse(s, provider);

    /// <inheritdoc/>
    public static PersonName Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => PersonNameParse.Parse(s, provider);

    /// <inheritdoc/>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out PersonName result)
        => PersonNameParse.TryParse(s, provider, out result);

    /// <inheritdoc/>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out PersonName result)
        => PersonNameParse.TryParse(s, provider, out result);

    #endregion

    #region Comparison

    /// <inheritdoc/>
    public int CompareTo(PersonName other)
        => string.Compare(Value, other.Value, StringComparison.Ordinal);

    /// <summary>Determines whether one person name is less than another.</summary>
    /// <param name="left">The first name to compare.</param>
    /// <param name="right">The second name to compare.</param>
    /// <returns><see langword="true"/> if <paramref name="left"/> is less than <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
    public static bool operator <(PersonName left, PersonName right)
        => left.CompareTo(right) < 0;

    /// <summary>Determines whether one person name is less than or equal to another.</summary>
    /// <param name="left">The first name to compare.</param>
    /// <param name="right">The second name to compare.</param>
    /// <returns><see langword="true"/> if <paramref name="left"/> is less than or equal to <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
    public static bool operator <=(PersonName left, PersonName right)
        => left.CompareTo(right) <= 0;

    /// <summary>Determines whether one person name is greater than another.</summary>
    /// <param name="left">The first name to compare.</param>
    /// <param name="right">The second name to compare.</param>
    /// <returns><see langword="true"/> if <paramref name="left"/> is greater than <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
    public static bool operator >(PersonName left, PersonName right)
        => left.CompareTo(right) > 0;

    /// <summary>Determines whether one person name is greater than or equal to another.</summary>
    /// <param name="left">The first name to compare.</param>
    /// <param name="right">The second name to compare.</param>
    /// <returns><see langword="true"/> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>; otherwise, <see langword="false"/>.</returns>
    public static bool operator >=(PersonName left, PersonName right)
        => left.CompareTo(right) >= 0;

    #endregion

    #region Format

    /// <inheritdoc/>
    public override string ToString()
        => Value;

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => PersonNameFormat.Format(Value, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => PersonNameFormat.TryFormat(Value, destination, out charsWritten, format, provider);

    #endregion

    /// <summary>Converts a person name to its string representation.</summary>
    /// <param name="personName">The <see cref="PersonName"/> to convert.</param>
    /// <returns>The normalized complete name represented by <paramref name="personName"/>.</returns>
    public static explicit operator string(PersonName personName)
        => personName.Value;
}
