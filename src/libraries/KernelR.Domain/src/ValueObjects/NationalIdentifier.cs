using KernelR.Domain.ValueObjects.Abstraction;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a validated national identifier associated with a country.
/// </summary>
/// <remarks>
/// <para>
/// The identifier is stored as ASCII decimal digits. ASCII, Persian, and
/// Arabic-Indic decimal digits are accepted as input and normalized to ASCII.
/// </para>
/// <para>
/// The associated country code determines the validation rules applied to
/// the identifier. Iranian and Afghan national identifiers are supported.
/// </para>
/// <para>
/// The identifier is immutable. Leading zeros are preserved, and the value
/// is treated as a sequence of decimal digits rather than a numeric value.
/// </para>
/// <para>
/// The default instance represents an uninitialized identifier. Its
/// <see cref="Value"/> is an empty string and its <see cref="CountryCode"/>
/// is the default country code.
/// </para>
/// </remarks>
public readonly record struct NationalIdentifier :
    IValueObject,
    IParsable<NationalIdentifier>,
    ISpanParsable<NationalIdentifier>,
    IFormattable,
    ISpanFormattable
{
    private readonly string? _value;
    private readonly CountryCode _countryCode;

    /// <summary>
    /// Gets the normalized identifier value containing ASCII decimal digits.
    /// </summary>
    /// <value>
    /// The normalized identifier, or an empty string if this instance is
    /// the default value.
    /// </value>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets the country code associated with the identifier.
    /// </summary>
    /// <value>
    /// The country code associated with this instance, or the default
    /// country code if this instance is uninitialized.
    /// </value>
    public CountryCode CountryCode => _countryCode;

    /// <summary>
    /// Gets the number of decimal digits in the identifier.
    /// </summary>
    /// <value>
    /// The number of characters in <see cref="Value"/>.
    /// </value>
    public int Length => Value.Length;

    /// <summary>
    /// Gets a value indicating whether the identifier contains no digits.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if <see cref="Value"/> is empty; otherwise,
    /// <see langword="false"/>.
    /// </value>
    public bool IsEmpty => Value.Length == 0;

    /// <summary>
    /// Gets a value indicating whether this instance is the default value.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if this instance has not been initialized
    /// with a validated identifier; otherwise, <see langword="false"/>.
    /// </value>
    public bool IsDefault => _value is null;

    /// <summary>
    /// Gets the decimal digit at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the digit.</param>
    /// <value>The digit at the specified index.</value>
    /// <exception cref="IndexOutOfRangeException">
    /// <paramref name="index"/> is less than zero or greater than or equal
    /// to <see cref="Length"/>.
    /// </exception>
    public char this[int index] => Value[index];

    /// <summary>
    /// Initializes a new instance by parsing a country-prefixed identifier.
    /// </summary>
    /// <param name="value">
    /// The identifier in the format <c>CC value</c>, where <c>CC</c> is a
    /// two-letter country code followed by a single space and the identifier.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> does not represent a valid country-prefixed
    /// national identifier.
    /// </exception>
    public NationalIdentifier(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!NationalIdentifierParse.TryParse(StringOperations.AsSpan(value), out string normalizedValue, out CountryCode countryCode))
        {
            throw new ArgumentException(
                "The specified value is not a valid national identifier.",
                nameof(value));
        }

        _value = normalizedValue;
        _countryCode = countryCode;
    }

    /// <summary>
    /// Initializes a new instance using the specified identifier and country code.
    /// </summary>
    /// <param name="value">
    /// The national identifier digits. ASCII, Persian, and Arabic-Indic
    /// decimal digits are supported.
    /// </param>
    /// <param name="countryCode">
    /// The two-letter ISO 3166-1 alpha-2 country code.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> or <paramref name="countryCode"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The country code is invalid, or the identifier is invalid for
    /// the specified country.
    /// </exception>
    public NationalIdentifier(string value, string countryCode)
        : this(value, ParseCountryCode(countryCode)) { }

    /// <summary>
    /// Initializes a new instance using the specified identifier and country code.
    /// </summary>
    /// <param name="value">
    /// The national identifier digits. ASCII, Persian, and Arabic-Indic
    /// decimal digits are supported.
    /// </param>
    /// <param name="countryCode">
    /// The country code associated with the identifier.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="countryCode"/> is the default value, or the identifier
    /// is invalid for the specified country.
    /// </exception>
    public NationalIdentifier(string value, CountryCode countryCode)
    {
        ArgumentNullException.ThrowIfNull(value);

        CountryCode validatedCountryCode = GetCountryCode(countryCode);

        if (!NationalIdentifierParse.TryParse(StringOperations.AsSpan(value), validatedCountryCode, out string normalizedValue))
        {
            throw new ArgumentException(
                "The national identifier is invalid for the specified country.",
                nameof(value));
        }

        _value = normalizedValue;
        _countryCode = validatedCountryCode;
    }

    /// <summary>
    /// Initializes a new instance using a <see cref="Number"/> and a country code.
    /// </summary>
    /// <param name="value">
    /// The decimal digit sequence representing the national identifier.
    /// </param>
    /// <param name="countryCode">
    /// The two-letter ISO 3166-1 alpha-2 country code.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is the default value, the country code is
    /// invalid, or the identifier is invalid for the specified country.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="countryCode"/> is <see langword="null"/>.
    /// </exception>
    public NationalIdentifier(Number value, string countryCode)
        : this(GetNumberValue(value), countryCode) { }

    /// <summary>
    /// Initializes a new instance using a <see cref="Number"/> and a country code.
    /// </summary>
    /// <param name="value">
    /// The decimal digit sequence representing the national identifier.
    /// </param>
    /// <param name="countryCode">
    /// The country code associated with the identifier.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is the default value,
    /// <paramref name="countryCode"/> is the default value, or the identifier
    /// is invalid for the specified country.
    /// </exception>
    public NationalIdentifier(Number value, CountryCode countryCode)
        : this(GetNumberValue(value), countryCode) { }

    private NationalIdentifier(string normalizedValue, CountryCode countryCode, bool _)
    {
        _value = normalizedValue;
        _countryCode = countryCode;
    }

    /// <summary>
    /// Creates an instance from an already validated identifier value.
    /// </summary>
    /// <param name="normalizedValue">The normalized ASCII identifier digits.</param>
    /// <param name="countryCode">The validated country code.</param>
    /// <returns>A validated <see cref="NationalIdentifier"/> instance.</returns>
    internal static NationalIdentifier CreateValidated(string normalizedValue, CountryCode countryCode)
        => new(normalizedValue, countryCode, true);

    /// <summary>
    /// Determines whether the specified country-prefixed identifier is valid.
    /// </summary>
    /// <param name="value">
    /// The identifier in the format <c>CC value</c>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the specified value represents a valid
    /// national identifier; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(string? value)
        => NationalIdentifierParse.IsValid(value);

    /// <summary>
    /// Determines whether the specified country-prefixed identifier is valid.
    /// </summary>
    /// <param name="value">
    /// The character sequence containing the country code and identifier.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the specified value represents a valid
    /// national identifier; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> value)
        => NationalIdentifierParse.IsValid(value);

    /// <summary>
    /// Parses a country-prefixed national identifier.
    /// </summary>
    /// <param name="s">
    /// The string containing the country code and identifier in the format
    /// <c>CC value</c>.
    /// </param>
    /// <returns>The parsed <see cref="NationalIdentifier"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid national identifier.
    /// </exception>
    public static NationalIdentifier Parse(string s)
        => NationalIdentifierParse.Parse(s, null);

    /// <summary>
    /// Parses a country-prefixed national identifier.
    /// </summary>
    /// <param name="s">
    /// The string containing the country code and identifier in the format
    /// <c>CC value</c>.
    /// </param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <returns>The parsed <see cref="NationalIdentifier"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="s"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid national identifier.
    /// </exception>
    public static NationalIdentifier Parse(string s, IFormatProvider? provider)
        => NationalIdentifierParse.Parse(s, provider);

    /// <summary>
    /// Parses a country-prefixed national identifier from a character span.
    /// </summary>
    /// <param name="s">
    /// The character span containing the country code and identifier
    /// in the format <c>CC value</c>.
    /// </param>
    /// <returns>The parsed <see cref="NationalIdentifier"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid national identifier.
    /// </exception>
    public static NationalIdentifier Parse(ReadOnlySpan<char> s)
        => NationalIdentifierParse.Parse(s, null);

    /// <summary>
    /// Parses a country-prefixed national identifier from a character span.
    /// </summary>
    /// <param name="s">
    /// The character span containing the country code and identifier
    /// in the format <c>CC value</c>.
    /// </param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <returns>The parsed <see cref="NationalIdentifier"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> does not represent a valid national identifier.
    /// </exception>
    public static NationalIdentifier Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => NationalIdentifierParse.Parse(s, provider);

    /// <summary>
    /// Attempts to parse a country-prefixed national identifier.
    /// </summary>
    /// <param name="s">
    /// The string containing the country code and identifier in the format
    /// <c>CC value</c>, or <see langword="null"/>.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed identifier if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, out NationalIdentifier result)
        => NationalIdentifierParse.TryParse(s, out result);

    /// <summary>
    /// Attempts to parse a country-prefixed national identifier.
    /// </summary>
    /// <param name="s">
    /// The string containing the country code and identifier in the format
    /// <c>CC value</c>, or <see langword="null"/>.
    /// </param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed identifier if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out NationalIdentifier result)
        => NationalIdentifierParse.TryParse(s, provider, out result);

    /// <summary>
    /// Attempts to parse a country-prefixed national identifier from a character span.
    /// </summary>
    /// <param name="s">
    /// The character span containing the country code and identifier
    /// in the format <c>CC value</c>.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed identifier if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NationalIdentifier result)
        => NationalIdentifierParse.TryParse(s, out result);

    /// <summary>
    /// Attempts to parse a country-prefixed national identifier from a character span.
    /// </summary>
    /// <param name="s">
    /// The character span containing the country code and identifier
    /// in the format <c>CC value</c>.
    /// </param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the parsed identifier if the
    /// operation succeeds; otherwise, contains the default value.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if parsing succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NationalIdentifier result)
        => NationalIdentifierParse.TryParse(s, provider, out result);

    /// <summary>
    /// Determines whether the identifier contains the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the character is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(char value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the identifier contains the specified string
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
    /// Determines whether the identifier contains the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the string is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool Contains(string value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the identifier contains the specified character sequence.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the sequence is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value)
        => StringOperations.Contains(Value, value);

    /// <summary>
    /// Determines whether the identifier contains the specified character
    /// sequence using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the sequence is found; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.Contains(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the identifier starts with the specified character.
    /// </summary>
    /// <param name="value">The character to compare with the first character.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier starts with the specified
    /// character; otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(char value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier starts with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare with the beginning of the identifier.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier starts with the specified
    /// string; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool StartsWith(string value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier starts with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare with the beginning of the identifier.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier starts with the specified
    /// string; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool StartsWith(string value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the identifier starts with the specified character sequence.
    /// </summary>
    /// <param name="value">The character sequence to compare with the beginning of the identifier.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier starts with the sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value)
        => StringOperations.StartsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier starts with the specified character
    /// sequence using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character sequence to compare with the beginning of the identifier.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier starts with the sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.StartsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the identifier ends with the specified character.
    /// </summary>
    /// <param name="value">The character to compare with the last character.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier ends with the specified
    /// character; otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(char value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier ends with the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to compare with the end of the identifier.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier ends with the specified
    /// string; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool EndsWith(string value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier ends with the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to compare with the end of the identifier.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier ends with the specified
    /// string; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool EndsWith(string value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Determines whether the identifier ends with the specified character sequence.
    /// </summary>
    /// <param name="value">The character sequence to compare with the end of the identifier.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier ends with the sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value)
        => StringOperations.EndsWith(Value, value);

    /// <summary>
    /// Determines whether the identifier ends with the specified character
    /// sequence using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character sequence to compare with the end of the identifier.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier ends with the sequence;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.EndsWith(Value, value, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    public int IndexOf(char value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the first occurrence of the specified character,
    /// starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the character
    /// is not found.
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
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int IndexOf(char value, int startIndex, int count)
        => StringOperations.IndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the first occurrence of the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOf(string value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the first occurrence of the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOf(string value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of the specified string,
    /// starting at the specified index.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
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
    /// Searches for the first occurrence of the specified string,
    /// starting at the specified index and using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOf(string value, int startIndex, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, startIndex, comparisonType);

    /// <summary>
    /// Searches for the specified string within the specified range
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int IndexOf(string value, int startIndex, int count)
        => StringOperations.IndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the specified string within the specified range
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, startIndex, count, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of the specified character sequence.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the sequence
    /// is not found.
    /// </returns>
    public int IndexOf(ReadOnlySpan<char> value)
        => StringOperations.IndexOf(Value, value);

    /// <summary>
    /// Searches for the first occurrence of the specified character sequence
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the first occurrence, or -1 if the sequence
    /// is not found.
    /// </returns>
    public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.IndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified character.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    public int LastIndexOf(char value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches backward for the specified character,
    /// starting at the specified index.
    /// </summary>
    /// <param name="value">The character to locate.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the character
    /// is not found.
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
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the character
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int LastIndexOf(char value, int startIndex, int count)
        => StringOperations.LastIndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the last occurrence of the specified string
    /// using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOf(string value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified string
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOf(string value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches backward for the specified string,
    /// starting at the specified index.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(string value, int startIndex)
        => StringOperations.LastIndexOf(Value, value, startIndex);

    /// <summary>
    /// Searches backward for the specified string, starting at the specified
    /// index and using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, startIndex, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified string
    /// within the specified range using ordinal comparison.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, int count)
        => StringOperations.LastIndexOf(Value, value, startIndex, count);

    /// <summary>
    /// Searches for the last occurrence of the specified string within the
    /// specified range using the specified comparison rules.
    /// </summary>
    /// <param name="value">The string to locate.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the string
    /// is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, startIndex, count, comparisonType);

    /// <summary>
    /// Searches for the last occurrence of the specified character sequence.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the sequence
    /// is not found.
    /// </returns>
    public int LastIndexOf(ReadOnlySpan<char> value)
        => StringOperations.LastIndexOf(Value, value);

    /// <summary>
    /// Searches for the last occurrence of the specified character sequence
    /// using the specified comparison rules.
    /// </summary>
    /// <param name="value">The character sequence to locate.</param>
    /// <param name="comparisonType">The string comparison rules to use.</param>
    /// <returns>
    /// The zero-based index of the last occurrence, or -1 if the sequence
    /// is not found.
    /// </returns>
    public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType)
        => StringOperations.LastIndexOf(Value, value, comparisonType);

    /// <summary>
    /// Searches for the first occurrence of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int IndexOfAny(char[] anyOf)
        => StringOperations.IndexOfAny(Value, anyOf);

    /// <summary>
    /// Searches for any character in the specified array,
    /// starting at the specified index.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int IndexOfAny(char[] anyOf, int startIndex)
        => StringOperations.IndexOfAny(Value, anyOf, startIndex);

    /// <summary>
    /// Searches for any character in the specified array within the specified range.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <param name="startIndex">The zero-based index at which the search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the first matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int IndexOfAny(char[] anyOf, int startIndex, int count)
        => StringOperations.IndexOfAny(Value, anyOf, startIndex, count);

    /// <summary>
    /// Searches for the last occurrence of any character in the specified array.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf)
        => StringOperations.LastIndexOfAny(Value, anyOf);

    /// <summary>
    /// Searches backward for any character in the specified array,
    /// starting at the specified index.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is outside the valid range.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf, int startIndex)
        => StringOperations.LastIndexOfAny(Value, anyOf, startIndex);

    /// <summary>
    /// Searches backward for any character in the specified array
    /// within the specified range.
    /// </summary>
    /// <param name="anyOf">The characters to search for.</param>
    /// <param name="startIndex">The zero-based index at which the backward search begins.</param>
    /// <param name="count">The number of characters to search.</param>
    /// <returns>
    /// The zero-based index of the last matching character, or -1 if none
    /// of the specified characters is found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="anyOf"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
        => StringOperations.LastIndexOfAny(Value, anyOf, startIndex, count);

    /// <summary>
    /// Copies the identifier digits into a new character array.
    /// </summary>
    /// <returns>A character array containing the identifier digits.</returns>
    public char[] ToCharArray()
        => StringOperations.ToCharArray(Value);

    /// <summary>
    /// Attempts to copy the identifier digits into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns>
    /// <see langword="true"/> if the identifier was copied successfully;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryCopyTo(Span<char> destination)
        => StringOperations.TryCopyTo(Value, destination);

    /// <summary>
    /// Copies the identifier digits into the specified destination span.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="destination"/> is shorter than the identifier.
    /// </exception>
    public void CopyTo(Span<char> destination)
        => StringOperations.CopyTo(Value, destination);

    /// <summary>
    /// Returns a read-only span over the identifier digits.
    /// </summary>
    /// <returns>A read-only span containing the identifier digits.</returns>
    public ReadOnlySpan<char> AsSpan()
        => StringOperations.AsSpan(Value);

    /// <summary>
    /// Returns a read-only span starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only span containing the remaining identifier digits.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start)
        => StringOperations.AsSpan(Value, start);

    /// <summary>
    /// Returns a read-only span containing the specified range of identifier digits.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only span containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public ReadOnlySpan<char> AsSpan(int start, int length)
        => StringOperations.AsSpan(Value, start, length);

    /// <summary>
    /// Returns a read-only memory representation of the identifier digits.
    /// </summary>
    /// <returns>A read-only memory containing the identifier digits.</returns>
    public ReadOnlyMemory<char> AsMemory()
        => StringOperations.AsMemory(Value);

    /// <summary>
    /// Returns a read-only memory starting at the specified index.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <returns>A read-only memory containing the remaining identifier digits.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is outside the valid range.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start)
        => StringOperations.AsMemory(Value, start);

    /// <summary>
    /// Returns a read-only memory containing the specified range of identifier digits.
    /// </summary>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of characters to include.</param>
    /// <returns>A read-only memory containing the specified range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified range is outside the bounds of the identifier.
    /// </exception>
    public ReadOnlyMemory<char> AsMemory(int start, int length)
        => StringOperations.AsMemory(Value, start, length);

    /// <summary>
    /// Returns the identifier using its default general format.
    /// </summary>
    /// <returns>
    /// The identifier digits represented using ASCII decimal digits,
    /// without a country-code prefix or dash separators.
    /// </returns>
    public override string ToString()
        => NationalIdentifierFormat.Format(Value, CountryCode.Value);

    /// <summary>
    /// Returns the identifier using the specified format.
    /// </summary>
    /// <param name="format">
    /// The format to use. Supported formats are:
    /// <list type="bullet">
    /// <item><description><c>G</c>: ASCII decimal digits.</description></item>
    /// <item><description><c>P</c>: Persian digits.</description></item>
    /// <item><description><c>A</c>: Arabic-Indic digits.</description></item>
    /// <item><description><c>CG</c>, <c>CP</c>, <c>CA</c>: include the country-code prefix.</description></item>
    /// <item><description><c>DG</c>, <c>DP</c>, <c>DA</c>: use country-specific dash separators.</description></item>
    /// <item><description><c>CDG</c>, <c>CDP</c>, <c>CDA</c>: include the country-code prefix and dash separators.</description></item>
    /// </list>
    /// A <see langword="null"/> or empty format is equivalent to <c>G</c>.
    /// </param>
    /// <param name="formatProvider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <returns>The formatted identifier.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format, or the
    /// requested dash format is not supported for the associated country
    /// or identifier length.
    /// </exception>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => NationalIdentifierFormat.Format(Value, CountryCode.Value, format);

    /// <summary>
    /// Attempts to format the identifier into the specified destination span.
    /// </summary>
    /// <param name="destination">The span into which the formatted identifier is written.</param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters written
    /// to <paramref name="destination"/>.
    /// </param>
    /// <param name="format">
    /// The format to use. Supported formats are <c>G</c>, <c>P</c>, <c>A</c>,
    /// <c>CG</c>, <c>CP</c>, <c>CA</c>, <c>DG</c>, <c>DP</c>, <c>DA</c>,
    /// <c>CDG</c>, <c>CDP</c>, and <c>CDA</c>. An empty format is equivalent
    /// to <c>G</c>.
    /// </param>
    /// <param name="provider">
    /// An object that supplies culture-specific formatting information.
    /// This parameter is ignored.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if formatting succeeds; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    /// <exception cref="FormatException">
    /// <paramref name="format"/> specifies an unsupported format, or the
    /// requested dash format is not supported for the associated country
    /// or identifier length.
    /// </exception>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => NationalIdentifierFormat.TryFormat(AsSpan(), StringOperations.AsSpan(CountryCode.Value), destination, out charsWritten, format);

    /// <summary>
    /// Converts a <see cref="NationalIdentifier"/> to its default string representation.
    /// </summary>
    /// <param name="value">The identifier to convert.</param>
    /// <returns>
    /// The identifier digits represented using ASCII decimal digits,
    /// without a country-code prefix or dash separators.
    /// </returns>
    public static explicit operator string(NationalIdentifier value)
        => value.ToString();

    private static CountryCode ParseCountryCode(string countryCode)
    {
        ArgumentNullException.ThrowIfNull(countryCode);

        return CountryCode.TryParse(countryCode, null, out CountryCode parsedCountryCode)
            ? parsedCountryCode
            : throw new ArgumentException("The specified country code is invalid.", nameof(countryCode));
    }

    private static CountryCode GetCountryCode(CountryCode countryCode)
        => !countryCode.IsDefault
            ? countryCode
            : throw new ArgumentException("Country code cannot be default.", nameof(countryCode));

    private static string GetNumberValue(Number value)
        => !value.IsDefault
            ? value.Value
            : throw new ArgumentException("Number cannot be default.", nameof(value));
}
