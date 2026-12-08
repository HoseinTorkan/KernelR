
using KernelR.Domain.ValueObjects.Abstraction;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a validated international mobile phone number in E.164 format.
/// </summary>
/// <remarks>
/// <para>
/// The phone number is stored in normalized E.164 format, using an international
/// calling code and ASCII decimal digits.
/// </para>
/// <para>
/// ASCII, Persian, and Arabic-Indic digits are accepted as input and normalized
/// to ASCII digits. Ordinary spaces and hyphens are allowed as input separators
/// and are removed during normalization.
/// </para>
/// <para>
/// The type provides string-like operations without exposing mutable access to
/// its underlying value.
/// </para>
/// </remarks>
public readonly record struct PhoneNumber :
    IValueObject,
    IParsable<PhoneNumber>,
    ISpanParsable<PhoneNumber>,
    IFormattable,
    ISpanFormattable,
    IComparable<PhoneNumber>,
    IEnumerable<char>
{
    private readonly string? _value;

    /// <summary>
    /// Gets the maximum length of a normalized phone number, including the
    /// international prefix.
    /// </summary>
    public const int MaxLength = PhoneNumberValidator.MaxLength;

    /// <summary>
    /// Gets the maximum number of digits allowed in a normalized phone number,
    /// excluding the international prefix.
    /// </summary>
    public const int MaxDigitCount = PhoneNumberValidator.MaxDigitCount;

    /// <summary>
    /// Gets the normalized phone number in E.164 format.
    /// </summary>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the length of the normalized phone number.
    /// </summary>
    public int Length => Value.Length;

    /// <summary>
    /// Gets a value indicating whether the phone number is empty.
    /// </summary>
    public bool IsEmpty => Value.Length == 0;

    /// <summary>
    /// Gets a value indicating whether the phone number is the default value.
    /// </summary>
    public bool IsDefault => _value is null;

    /// <summary>
    /// Gets the international calling code of the phone number.
    /// </summary>
    public string CallingCode =>
        IsEmpty ? string.Empty : PhoneNumberValidator.GetCallingCode(Value.AsSpan(1));

    /// <summary>
    /// Gets the national significant number without the international calling code.
    /// </summary>
    public string NationalNumber
    {
        get
        {
            if (IsEmpty)
                return string.Empty;

            int callingCodeLength = CallingCode.Length;

            return StringOperations.Substring(Value, callingCodeLength + 1);
        }
    }

    /// <summary>
    /// Gets the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to retrieve.</param>
    /// <returns>The character at the specified index.</returns>
    /// <exception cref="IndexOutOfRangeException">
    /// <paramref name="index"/> is outside the bounds of the phone number.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Initializes a new instance of the <see cref="PhoneNumber"/> structure.
    /// </summary>
    /// <param name="value">The international mobile phone number to validate.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is not a valid international mobile phone number.
    /// </exception>
    public PhoneNumber(string value)
        => _value = PhoneNumberParse.NormalizeOrThrow(value);

    private PhoneNumber(ReadOnlySpan<char> value)
        => _value = value.ToString();

    /// <summary>
    /// Creates a phone number from a value that has already been validated
    /// and normalized.
    /// </summary>
    /// <param name="value">The normalized phone number.</param>
    /// <returns>A new <see cref="PhoneNumber"/> instance.</returns>
    internal static PhoneNumber CreateValidated(string value)
        => new(value.AsSpan());

    /// <summary>
    /// Determines whether the specified string represents a valid international
    /// mobile phone number.
    /// </summary>
    /// <param name="value">The string to validate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is valid; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool IsValid(string? value)
        => PhoneNumberParse.IsValid(value);

    /// <summary>
    /// Determines whether the specified character span represents a valid
    /// international mobile phone number.
    /// </summary>
    /// <param name="value">The character span to validate.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is valid; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> value)
        => PhoneNumberParse.IsValid(value);

    /// <inheritdoc />
    public static PhoneNumber Parse(string s)
        => PhoneNumberParse.Parse(s, null);

    /// <inheritdoc />
    public static PhoneNumber Parse(string s, IFormatProvider? provider)
        => PhoneNumberParse.Parse(s, provider);

    /// <inheritdoc />
    public static PhoneNumber Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => PhoneNumberParse.Parse(s, provider);

    /// <inheritdoc />
    public static bool TryParse(
        string? s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out PhoneNumber result)
        => PhoneNumberParse.TryParse(s, provider, out result);

    /// <inheritdoc />
    public static bool TryParse(
        ReadOnlySpan<char> s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out PhoneNumber result)
        => PhoneNumberParse.TryParse(s, provider, out result);

    /// <inheritdoc />
    public override string ToString()
        => PhoneNumberFormat.Format(Value);

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider)
        => PhoneNumberFormat.Format(Value, format);

    /// <inheritdoc />
    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        => PhoneNumberFormat.TryFormat(Value, destination, out charsWritten, format);

    /// <summary>
    /// Converts a <see cref="PhoneNumber"/> to its normalized string representation.
    /// </summary>
    /// <param name="phoneNumber">The phone number to convert.</param>
    public static explicit operator string(PhoneNumber phoneNumber)
        => phoneNumber.Value;

    /// <summary>
    /// Determines whether the phone number contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the character is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the phone number contains the specified string.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the string is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(string value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the phone number contains the specified string,
    /// using the specified string comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>
    /// <see langword="true"/> if the string is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(string value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the phone number starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number starts with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the phone number starts with the specified string.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(string value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the phone number starts with the specified string,
    /// using the specified string comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(string value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the phone number ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number ends with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the phone number ends with the specified string.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(string value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the phone number ends with the specified string,
    /// using the specified string comparison.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>
    /// <see langword="true"/> if the phone number ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(string value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified
    /// character, starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting index.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    public int IndexOf(char value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified string.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    public int IndexOf(string value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the first occurrence of the specified
    /// string, using the specified string comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    public int IndexOf(string value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified string.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    public int LastIndexOf(string value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Reports the zero-based index of the last occurrence of the specified
    /// string, using the specified string comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    public int LastIndexOf(string value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Retrieves a substring from the phone number.
    /// </summary>
    /// <param name="startIndex">The zero-based starting character position.</param>
    /// <returns>The substring beginning at the specified position.</returns>
    public string Substring(int startIndex)
        => StringOperations.Substring(Value, startIndex);

    /// <summary>
    /// Retrieves a substring from the phone number.
    /// </summary>
    /// <param name="startIndex">The zero-based starting character position.</param>
    /// <param name="length">The number of characters to include in the substring.</param>
    /// <returns>The substring of the specified length.</returns>
    public string Substring(int startIndex, int length)
        => StringOperations.Substring(Value, startIndex, length);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified character
    /// are replaced with another character.
    /// </summary>
    /// <param name="oldValue">The character to replace.</param>
    /// <param name="newValue">The replacement character.</param>
    /// <returns>A new string containing the replacements.</returns>
    public string Replace(char oldValue, char newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced with another string.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string.</param>
    /// <returns>A new string containing the replacements.</returns>
    public string Replace(string oldValue, string? newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced with another string, using the specified comparison.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string.</param>
    /// <param name="comparisonType">The string comparison to use.</param>
    /// <returns>A new string containing the replacements.</returns>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType)
        => StringOperations.Replace(Value, oldValue, newValue, comparisonType);

    /// <summary>
    /// Returns a new string that right-aligns the characters by padding
    /// the left side with spaces to a specified total length.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>The padded string.</returns>
    public string PadLeft(int totalWidth)
        => StringOperations.PadLeft(Value, totalWidth);

    /// <summary>
    /// Returns a new string that right-aligns the characters by padding
    /// the left side with the specified character to a specified total length.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingChar">The padding character.</param>
    /// <returns>The padded string.</returns>
    public string PadLeft(int totalWidth, char paddingChar)
        => StringOperations.PadLeft(Value, totalWidth, paddingChar);

    /// <summary>
    /// Returns a new string that left-aligns the characters by padding
    /// the right side with spaces to a specified total length.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <returns>The padded string.</returns>
    public string PadRight(int totalWidth)
        => StringOperations.PadRight(Value, totalWidth);

    /// <summary>
    /// Returns a new string that left-aligns the characters by padding
    /// the right side with the specified character to a specified total length.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the resulting string.</param>
    /// <param name="paddingChar">The padding character.</param>
    /// <returns>The padded string.</returns>
    public string PadRight(int totalWidth, char paddingChar)
        => StringOperations.PadRight(Value, totalWidth, paddingChar);

    /// <summary>
    /// Returns a copy of the phone number with leading and trailing whitespace removed.
    /// </summary>
    /// <returns>The trimmed string.</returns>
    public string Trim()
        => StringOperations.Trim(Value);

    /// <summary>
    /// Copies the characters of the phone number to a new character array.
    /// </summary>
    /// <returns>A character array containing the phone number.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Copies the phone number into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException">
    /// The destination span is shorter than the phone number.
    /// </exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Attempts to copy the phone number into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns>
    /// <see langword="true"/> if the copy operation succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Returns a read-only span over the phone number.
    /// </summary>
    /// <returns>A read-only span representing the phone number.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>
    /// Returns a read-only span over the phone number, starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only span representing the specified portion of the phone number.</returns>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>
    /// Returns a read-only span over the phone number, starting at the specified index
    /// and containing the specified number of characters.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only span representing the specified portion of the phone number.</returns>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>
    /// Returns a read-only memory region over the phone number.
    /// </summary>
    /// <returns>A read-only memory region representing the phone number.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>
    /// Returns a read-only memory region over the phone number, starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only memory region representing the specified portion of the phone number.</returns>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>
    /// Returns a read-only memory region over the phone number, starting at the specified index
    /// and containing the specified number of characters.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only memory region representing the specified portion of the phone number.</returns>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    /// <inheritdoc />
    public int CompareTo(PhoneNumber other)
        => string.Compare(Value, other.Value, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether one phone number is less than another.
    /// </summary>
    public static bool operator <(PhoneNumber left, PhoneNumber right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one phone number is less than or equal to another.
    /// </summary>
    public static bool operator <=(PhoneNumber left, PhoneNumber right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one phone number is greater than another.
    /// </summary>
    public static bool operator >(PhoneNumber left, PhoneNumber right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one phone number is greater than or equal to another.
    /// </summary>
    public static bool operator >=(PhoneNumber left, PhoneNumber right)
        => left.CompareTo(right) >= 0;

    /// <summary>
    /// Returns an enumerator that iterates through the characters of the phone number.
    /// </summary>
    /// <returns>An enumerator for the characters of the phone number.</returns>
    public IEnumerator<char> GetEnumerator()
        => ((IEnumerable<char>)Value).GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();
}
