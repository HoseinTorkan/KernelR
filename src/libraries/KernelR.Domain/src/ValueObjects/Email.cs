using KernelR.Domain.ValueObjects.Abstraction;
using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a validated email address.
/// </summary>
/// <remarks>
/// <para>
/// Email addresses are normalized to lowercase when created. Persian and
/// Arabic-Indic digits are converted to ASCII digits during parsing.
/// </para>
/// <para>
/// The local part and domain are stored together as a single normalized value.
/// </para>
/// <para>
/// The type supports formatting the complete email address or its individual
/// components using ASCII, Persian, or Arabic-Indic digits.
/// </para>
/// </remarks>
public readonly record struct Email :
    IValueObject,
    IParsable<Email>,
    ISpanParsable<Email>,
    IFormattable,
    ISpanFormattable,
    IComparable<Email>
{
    private readonly string? _value;

    /// <summary>
    /// Gets the maximum allowed length of an email address.
    /// </summary>
    public const int MaxLength = EmailValidator.MaxLength;

    /// <summary>
    /// Gets the maximum allowed length of the local part of an email address.
    /// </summary>
    public const int MaxLocalPartLength = EmailValidator.MaxLocalPartLength;

    /// <summary>
    /// Gets the normalized email address.
    /// </summary>
    /// <remarks>
    /// The value is stored in lowercase with ASCII digits.
    /// </remarks>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the length of the email address.
    /// </summary>
    public int Length => Value.Length;

    /// <summary>
    /// Gets a value indicating whether the email address is empty.
    /// </summary>
    public bool IsEmpty => Value.Length == 0;

    /// <summary>
    /// Gets a value indicating whether the email address is the default value.
    /// </summary>
    public bool IsDefault => _value is null;

    /// <summary>
    /// Gets the character at the specified position.
    /// </summary>
    /// <param name="index">The zero-based index of the character.</param>
    /// <returns>The character at the specified position.</returns>
    /// <exception cref="IndexOutOfRangeException">
    /// The index is outside the bounds of the email address.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Gets the local part of the email address.
    /// </summary>
    public string LocalPart
    {
        get
        {
            if (IsEmpty)
                return string.Empty;

            int atIndex = StringOperations.IndexOf(Value, '@');

            return StringOperations.Substring(Value, 0, atIndex);
        }
    }

    /// <summary>
    /// Gets the domain part of the email address.
    /// </summary>
    public string Domain
    {
        get
        {
            if (IsEmpty)
                return string.Empty;

            int atIndex = StringOperations.IndexOf(Value, '@');

            return StringOperations.Substring(Value, atIndex + 1);
        }
    }

    /// <summary>
    /// Gets a masked representation of the email address.
    /// </summary>
    /// <remarks>
    /// The first character of the local part is retained, followed by three
    /// asterisks and the original domain.
    /// </remarks>
    public string Masked
    {
        get
        {
            if (IsEmpty)
                return string.Empty;

            int atIndex = StringOperations.IndexOf(Value, '@');

            return string.Concat(
                StringOperations.Substring(Value, 0, 1),
                "***",
                StringOperations.Substring(Value, atIndex));
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Email"/> struct.
    /// </summary>
    /// <param name="value">The email address to validate and normalize.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is not a valid email address.
    /// </exception>
    public Email(string value)
        => _value = EmailParse.NormalizeOrThrow(value);

    private Email(ReadOnlySpan<char> value)
        => _value = value.ToString();

    internal static Email CreateValidated(string value)
        => new(value.AsSpan());

    /// <summary>
    /// Determines whether the specified string is a valid email address.
    /// </summary>
    /// <param name="value">The email address to validate.</param>
    /// <returns>
    /// <see langword="true"/> if the value is a valid email address;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(string? value)
        => EmailParse.IsValid(value);

    /// <summary>
    /// Determines whether the specified character span is a valid email address.
    /// </summary>
    /// <param name="value">The email address to validate.</param>
    /// <returns>
    /// <see langword="true"/> if the value is a valid email address;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> value)
        => EmailParse.IsValid(value);

    /// <summary>
    /// Converts the specified string representation of an email address to
    /// its <see cref="Email"/> equivalent.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <returns>The parsed email address.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid email address.
    /// </exception>
    public static Email Parse(string s)
        => EmailParse.Parse(s, null);

    /// <summary>
    /// Converts the specified string representation of an email address to
    /// its <see cref="Email"/> equivalent using the specified format provider.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <returns>The parsed email address.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid email address.
    /// </exception>
    public static Email Parse(string s, IFormatProvider? provider)
        => EmailParse.Parse(s, provider);

    /// <summary>
    /// Converts the specified character span representing an email address to
    /// its <see cref="Email"/> equivalent.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <returns>The parsed email address.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid email address.
    /// </exception>
    public static Email Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => EmailParse.Parse(s, provider);

    /// <summary>
    /// Tries to convert the specified string representation of an email address
    /// to its <see cref="Email"/> equivalent.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed email address if the
    /// conversion succeeded; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the conversion succeeded; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Email result)
        => EmailParse.TryParse(s, provider, out result);

    /// <summary>
    /// Tries to convert the specified character span representing an email
    /// address to its <see cref="Email"/> equivalent.
    /// </summary>
    /// <param name="s">The character span to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <param name="result">
    /// When this method returns, contains the parsed email address if the
    /// conversion succeeded; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the conversion succeeded; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(
        ReadOnlySpan<char> s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out Email result)
        => EmailParse.TryParse(s, provider, out result);

    /// <summary>
    /// Returns the normalized email address using the general format.
    /// </summary>
    /// <returns>The normalized email address.</returns>
    public override string ToString()
        => EmailFormat.Format(Value);

    /// <summary>
    /// Formats the email address using the specified format.
    /// </summary>
    /// <param name="format">
    /// The format to use. Supported formats are G, P, A, L, D, LG, LP, LA,
    /// DG, DP, and DA.
    /// </param>
    /// <param name="formatProvider">
    /// An object that supplies culture-specific formatting information.
    /// </param>
    /// <returns>The formatted email address or component.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> is not supported.
    /// </exception>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => EmailFormat.Format(Value, format);

    /// <summary>
    /// Tries to format the email address into the specified character span.
    /// </summary>
    /// <param name="destination">The span in which to write the formatted value.</param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters written.
    /// </param>
    /// <param name="format">The format to use.</param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the formatting succeeded; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    /// <exception cref="FormatException">
    /// The specified format is not supported.
    /// </exception>
    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        => EmailFormat.TryFormat(Value, destination, out charsWritten, format);

    /// <summary>
    /// Converts an <see cref="Email"/> instance to its string representation.
    /// </summary>
    /// <param name="email">The email address to convert.</param>
    public static explicit operator string(Email email)
        => email.ToString();

    /// <summary>
    /// Determines whether the email address contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the character occurs in the email address;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the email address contains the specified string.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the string occurs in the email address;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(string value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the email address contains the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the string occurs in the email address;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Contains(string value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the email address starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the email address starts with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the email address starts with the specified string.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the email address starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(string value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the email address starts with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the email address starts with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(string value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the email address ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the email address ends with the character;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the email address ends with the specified string.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <returns>
    /// <see langword="true"/> if the email address ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(string value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the email address ends with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the email address ends with the string;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(string value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Searches for the specified character and returns its zero-based index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the character, or -1 if it is not found.
    /// </returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the specified character starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based starting position.</param>
    /// <returns>
    /// The zero-based index of the character, or -1 if it is not found.
    /// </returns>
    public int IndexOf(char value, int startIndex)
        => StringOperations.IndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches for the specified string and returns its zero-based index.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the string, or -1 if it is not found.
    /// </returns>
    public int IndexOf(string value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the specified string using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the string, or -1 if it is not found.
    /// </returns>
    public int IndexOf(string value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the specified string starting at the specified index
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based starting position.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the string, or -1 if it is not found.
    /// </returns>
    public int IndexOf(string value, int startIndex, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, startIndex, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the character, or -1 if it is not found.
    /// </returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified string.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the string, or -1 if it is not found.
    /// </returns>
    public int LastIndexOf(string value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified string using the
    /// specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the string, or -1 if it is not found.
    /// </returns>
    public int LastIndexOf(string value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Returns a substring from the specified starting position to the end
    /// of the email address.
    /// </summary>
    /// <param name="startIndex">The zero-based starting position.</param>
    /// <returns>The requested substring.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public string Substring(int startIndex)
        => StringOperations.Substring(Value, startIndex);

    /// <summary>
    /// Returns a substring of the specified length starting at the specified
    /// position.
    /// </summary>
    /// <param name="startIndex">The zero-based starting position.</param>
    /// <param name="length">The number of characters to return.</param>
    /// <returns>The requested substring.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the email address.
    /// </exception>
    public string Substring(int startIndex, int length)
        => StringOperations.Substring(Value, startIndex, length);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified
    /// character are replaced with another character.
    /// </summary>
    /// <param name="oldValue">The character to replace.</param>
    /// <param name="newValue">The replacement character.</param>
    /// <returns>The resulting string.</returns>
    public string Replace(char oldValue, char newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced with another string.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string.</param>
    /// <returns>The resulting string.</returns>
    public string Replace(string oldValue, string? newValue)
        => StringOperations.Replace(Value, oldValue, newValue);

    /// <summary>
    /// Returns a new string in which all occurrences of the specified string
    /// are replaced using the specified comparison rules.
    /// </summary>
    /// <param name="oldValue">The string to replace.</param>
    /// <param name="newValue">The replacement string.</param>
    /// <param name="comparisonType">The comparison rules to use.</param>
    /// <returns>The resulting string.</returns>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType)
        => StringOperations.Replace(Value, oldValue, newValue, comparisonType);

    /// <summary>
    /// Returns a new string in which the specified string is inserted at
    /// the specified position.
    /// </summary>
    /// <param name="startIndex">The zero-based insertion position.</param>
    /// <param name="value">The string to insert.</param>
    /// <returns>The resulting string.</returns>
    public string Insert(int startIndex, string value)
        => StringOperations.Insert(Value, startIndex, value);

    /// <summary>
    /// Returns a new string in which all characters from the specified
    /// position to the end are removed.
    /// </summary>
    /// <param name="startIndex">The zero-based position at which removal begins.</param>
    /// <returns>The resulting string.</returns>
    public string Remove(int startIndex)
        => StringOperations.Remove(Value, startIndex);

    /// <summary>
    /// Returns a new string in which the specified number of characters
    /// are removed from the specified position.
    /// </summary>
    /// <param name="startIndex">The zero-based position at which removal begins.</param>
    /// <param name="count">The number of characters to remove.</param>
    /// <returns>The resulting string.</returns>
    public string Remove(int startIndex, int count)
        => StringOperations.Remove(Value, startIndex, count);

    /// <summary>
    /// Returns a new string padded on the left to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the result.</param>
    /// <returns>The padded string.</returns>
    public string PadLeft(int totalWidth)
        => StringOperations.PadLeft(Value, totalWidth);

    /// <summary>
    /// Returns a new string padded on the left with the specified character
    /// to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the result.</param>
    /// <param name="paddingChar">The character used for padding.</param>
    /// <returns>The padded string.</returns>
    public string PadLeft(int totalWidth, char paddingChar)
        => StringOperations.PadLeft(Value, totalWidth, paddingChar);

    /// <summary>
    /// Returns a new string padded on the right to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the result.</param>
    /// <returns>The padded string.</returns>
    public string PadRight(int totalWidth)
        => StringOperations.PadRight(Value, totalWidth);

    /// <summary>
    /// Returns a new string padded on the right with the specified character
    /// to the specified total width.
    /// </summary>
    /// <param name="totalWidth">The total number of characters in the result.</param>
    /// <param name="paddingChar">The character used for padding.</param>
    /// <returns>The padded string.</returns>
    public string PadRight(int totalWidth, char paddingChar)
        => StringOperations.PadRight(Value, totalWidth, paddingChar);

    /// <summary>
    /// Returns a copy of the email address with leading and trailing
    /// whitespace removed.
    /// </summary>
    /// <returns>The trimmed string.</returns>
    public string Trim()
        => StringOperations.Trim(Value);

    /// <summary>
    /// Copies the characters of the email address to a character array.
    /// </summary>
    /// <returns>A character array containing the email address.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Copies the specified range of characters to a character array.
    /// </summary>
    /// <param name="startIndex">The zero-based starting position.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A character array containing the requested range.</returns>
    public char[] ToCharArray(int startIndex, int length)
        => StringOperations.ToCharArray(Value, startIndex, length);

    /// <summary>
    /// Copies the email address into the specified character span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Copies the specified number of characters from the email address
    /// into a character array.
    /// </summary>
    /// <param name="sourceIndex">The zero-based source position.</param>
    /// <param name="destination">The destination character array.</param>
    /// <param name="destinationIndex">The zero-based destination position.</param>
    /// <param name="count">The number of characters to copy.</param>
    public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
        => StringOperations.CopyTo(Value, sourceIndex, destination, destinationIndex, count);

    /// <summary>
    /// Attempts to copy the email address into the specified character span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns>
    /// <see langword="true"/> if the characters were copied successfully;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Returns a read-only span over the entire email address.
    /// </summary>
    /// <returns>A read-only span containing the email address.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>
    /// Returns a read-only span beginning at the specified position.
    /// </summary>
    /// <param name="start">The zero-based starting position.</param>
    /// <returns>A read-only span containing the remaining characters.</returns>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>
    /// Returns a read-only span over the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting position.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only span containing the requested range.</returns>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>
    /// Returns a read-only memory region over the entire email address.
    /// </summary>
    /// <returns>A read-only memory region containing the email address.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>
    /// Returns a read-only memory region beginning at the specified position.
    /// </summary>
    /// <param name="start">The zero-based starting position.</param>
    /// <returns>A read-only memory region containing the remaining characters.</returns>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>
    /// Returns a read-only memory region over the specified range.
    /// </summary>
    /// <param name="start">The zero-based starting position.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only memory region containing the requested range.</returns>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    /// <summary>
    /// Compares the current email address with another email address.
    /// </summary>
    /// <param name="other">The email address to compare with.</param>
    /// <returns>
    /// A value less than zero if this instance precedes <paramref name="other"/>;
    /// zero if they are equal; or a value greater than zero if this instance
    /// follows <paramref name="other"/>.
    /// </returns>
    public int CompareTo(Email other)
        => StringOperations.Compare(Value, other.Value);

    /// <summary>
    /// Determines whether one email address precedes another.
    /// </summary>
    public static bool operator <(Email left, Email right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one email address precedes or equals another.
    /// </summary>
    public static bool operator <=(Email left, Email right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one email address follows another.
    /// </summary>
    public static bool operator >(Email left, Email right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one email address follows or equals another.
    /// </summary>
    public static bool operator >=(Email left, Email right)
        => left.CompareTo(right) >= 0;
}
