using KernelR.Domain.ValueObjects.Abstraction;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace KernelR.Domain.ValueObjects;

/// <summary>
/// Represents a monetary amount associated with a specific currency.
/// </summary>
/// <remarks>
/// <para>
/// The monetary amount is stored as a <see cref="decimal"/> and is independent
/// of the current culture.
/// </para>
/// <para>
/// String parsing uses an invariant numeric format. The comma character is
/// supported as an optional thousands separator, and the period character
/// is used as the decimal separator.
/// </para>
/// <para>
/// Formatting can use a specified <see cref="IFormatProvider"/>. The format
/// provider affects only the textual representation and never changes the
/// stored monetary amount.
/// </para>
/// <para>
/// The default value of this type is invalid because it does not contain
/// a valid currency code.
/// </para>
/// </remarks>
public readonly record struct Money :
    IValueObject,
    IParsable<Money>,
    ISpanParsable<Money>,
    IFormattable,
    ISpanFormattable,
    IComparable<Money>,
    IComparable
{
    private readonly decimal _amount;
    private readonly CurrencyCode _currencyCode;

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Money"/> structure.
    /// </summary>
    /// <param name="amount">The monetary amount.</param>
    /// <param name="currencyCode">The currency code associated with the amount.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="currencyCode"/> is the default value.
    /// </exception>
    public Money(decimal amount, CurrencyCode currencyCode)
    {
        MoneyValidator.ValidateCurrencyCode(currencyCode);

        _amount = amount;
        _currencyCode = currencyCode;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Money"/> structure
    /// from an invariant monetary string.
    /// </summary>
    /// <param name="value">
    /// A string containing an amount and a currency code separated by a space.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// <paramref name="value"/> does not represent a valid monetary value.
    /// </exception>
    public Money(string value)
    {
        this = MoneyParse.Parse(value);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the monetary amount.
    /// </summary>
    public decimal Amount => _amount;

    /// <summary>
    /// Gets the currency code associated with the monetary amount.
    /// </summary>
    public CurrencyCode CurrencyCode => _currencyCode;

    /// <summary>
    /// Gets a value indicating whether the monetary amount is zero.
    /// </summary>
    public bool IsZero => _amount == decimal.Zero;

    /// <summary>
    /// Gets a value indicating whether the monetary amount is positive.
    /// </summary>
    public bool IsPositive => _amount > decimal.Zero;

    /// <summary>
    /// Gets a value indicating whether the monetary amount is negative.
    /// </summary>
    public bool IsNegative => _amount < decimal.Zero;

    /// <summary>
    /// Gets a value indicating whether this instance is the default value.
    /// </summary>
    public bool IsDefault => _currencyCode.IsDefault;

    #endregion

    #region Factory Methods

    /// <summary>
    /// Creates a zero-valued monetary amount for the specified currency.
    /// </summary>
    /// <param name="currencyCode">The currency code.</param>
    /// <returns>A zero-valued monetary amount.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="currencyCode"/> is the default value.
    /// </exception>
    public static Money Zero(CurrencyCode currencyCode)
        => new(decimal.Zero, currencyCode);

    internal static Money CreateValidated(
    decimal amount,
    CurrencyCode currencyCode)
    => new(amount, currencyCode, true);

    private Money(decimal amount, CurrencyCode currencyCode, bool validated)
    {
        _amount = amount;
        _currencyCode = currencyCode;
    }

    #endregion

    #region Arithmetic Operations

    /// <summary>
    /// Adds another monetary amount to this instance.
    /// </summary>
    /// <param name="other">The monetary amount to add.</param>
    /// <returns>The sum of the two monetary amounts.</returns>
    /// <exception cref="InvalidOperationException">
    /// The currency codes do not match.
    /// </exception>
    public Money Add(Money other)
    {
        EnsureSameCurrency(other);

        return new(
            DecimalOperations.Add(_amount, other._amount),
            _currencyCode);
    }

    /// <summary>
    /// Subtracts another monetary amount from this instance.
    /// </summary>
    /// <param name="other">The monetary amount to subtract.</param>
    /// <returns>The difference between the two monetary amounts.</returns>
    /// <exception cref="InvalidOperationException">
    /// The currency codes do not match.
    /// </exception>
    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);

        return new(
            DecimalOperations.Subtract(_amount, other._amount),
            _currencyCode);
    }

    /// <summary>
    /// Multiplies the monetary amount by a scalar value.
    /// </summary>
    /// <param name="multiplier">The scalar multiplier.</param>
    /// <returns>The resulting monetary amount.</returns>
    public Money Multiply(decimal multiplier)
        => new(
            DecimalOperations.Multiply(_amount, multiplier),
            _currencyCode);

    /// <summary>
    /// Divides the monetary amount by a scalar value.
    /// </summary>
    /// <param name="divisor">The scalar divisor.</param>
    /// <returns>The resulting monetary amount.</returns>
    /// <exception cref="DivideByZeroException">
    /// <paramref name="divisor"/> is zero.
    /// </exception>
    public Money Divide(decimal divisor)
        => new(
            DecimalOperations.Divide(_amount, divisor),
            _currencyCode);

    /// <summary>
    /// Returns the additive inverse of this monetary amount.
    /// </summary>
    /// <returns>A monetary amount with the opposite sign.</returns>
    public Money Negate()
        => new(DecimalOperations.Negate(_amount), _currencyCode);

    /// <summary>
    /// Returns the absolute value of this monetary amount.
    /// </summary>
    /// <returns>The absolute monetary amount.</returns>
    public Money Abs()
        => new(DecimalOperations.Abs(_amount), _currencyCode);

    /// <summary>
    /// Rounds the monetary amount to the specified number of decimal places.
    /// </summary>
    /// <param name="decimals">The number of decimal places.</param>
    /// <returns>The rounded monetary amount.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="decimals"/> is less than zero or greater than 28.
    /// </exception>
    public Money Round(int decimals)
        => Round(decimals, MidpointRounding.ToEven);

    /// <summary>
    /// Rounds the monetary amount using the specified midpoint rounding rule.
    /// </summary>
    /// <param name="decimals">The number of decimal places.</param>
    /// <param name="mode">The midpoint rounding rule.</param>
    /// <returns>The rounded monetary amount.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="decimals"/> is less than zero or greater than 28.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="mode"/> is not a valid <see cref="MidpointRounding"/> value.
    /// </exception>
    public Money Round(int decimals, MidpointRounding mode)
        => new(
            DecimalOperations.Round(_amount, decimals, mode),
            _currencyCode);

    #endregion

    #region Comparison

    /// <summary>
    /// Compares this instance with another monetary amount.
    /// </summary>
    /// <param name="other">The monetary amount to compare.</param>
    /// <returns>
    /// A value less than zero if this instance is less than
    /// <paramref name="other"/>, zero if they are equal, or a value
    /// greater than zero if this instance is greater.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// The currency codes do not match.
    /// </exception>
    public int CompareTo(Money other)
    {
        EnsureSameCurrency(other);

        return _amount.CompareTo(other._amount);
    }

    /// <summary>
    /// Compares this instance with another object.
    /// </summary>
    /// <param name="obj">The object to compare.</param>
    /// <returns>
    /// A value less than zero if this instance precedes
    /// <paramref name="obj"/>, zero if they are equal, or a value
    /// greater than zero if this instance follows it.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="obj"/> is not a <see cref="Money"/> instance.
    /// </exception>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is Money other)
        {
            return CompareTo(other);
        }

        throw new ArgumentException(
            $"Object must be of type {nameof(Money)}.",
            nameof(obj));
    }

    #endregion

    #region Parsing

    /// <inheritdoc/>
    public static Money Parse(string s, IFormatProvider? provider)
        => MoneyParse.Parse(s);

    /// <inheritdoc/>
    public static Money Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => MoneyParse.Parse(s);

    /// <inheritdoc/>
    public static bool TryParse(
        [NotNullWhen(true)] string? s,
        IFormatProvider? provider,
        out Money result)
        => MoneyParse.TryParse(s, out result);

    /// <inheritdoc/>
    public static bool TryParse(
        ReadOnlySpan<char> s,
        IFormatProvider? provider,
        out Money result)
        => MoneyParse.TryParse(s, out result);

    #endregion

    #region Formatting

    /// <summary>
    /// Returns the invariant string representation of this monetary amount.
    /// </summary>
    /// <returns>
    /// The monetary amount followed by a space and its currency code.
    /// </returns>
    public override string ToString()
        => MoneyFormat.Format(
            _amount,
            _currencyCode,
            null,
            CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => MoneyFormat.Format(
            _amount,
            _currencyCode,
            format,
            formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        => MoneyFormat.TryFormat(
            _amount,
            _currencyCode,
            destination,
            out charsWritten,
            format,
            provider);

    #endregion

    #region Operators

    /// <summary>
    /// Adds two monetary amounts.
    /// </summary>
    public static Money operator +(Money left, Money right)
        => left.Add(right);

    /// <summary>
    /// Subtracts one monetary amount from another.
    /// </summary>
    public static Money operator -(Money left, Money right)
        => left.Subtract(right);

    /// <summary>
    /// Multiplies a monetary amount by a scalar.
    /// </summary>
    public static Money operator *(Money money, decimal multiplier)
        => money.Multiply(multiplier);

    /// <summary>
    /// Multiplies a scalar by a monetary amount.
    /// </summary>
    public static Money operator *(decimal multiplier, Money money)
        => money.Multiply(multiplier);

    /// <summary>
    /// Divides a monetary amount by a scalar.
    /// </summary>
    public static Money operator /(Money money, decimal divisor)
        => money.Divide(divisor);

    /// <summary>
    /// Returns the additive inverse of a monetary amount.
    /// </summary>
    public static Money operator -(Money money)
        => money.Negate();

    /// <summary>
    /// Determines whether one monetary amount is less than another.
    /// </summary>
    public static bool operator <(Money left, Money right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one monetary amount is greater than another.
    /// </summary>
    public static bool operator >(Money left, Money right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one monetary amount is less than or equal to another.
    /// </summary>
    public static bool operator <=(Money left, Money right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one monetary amount is greater than or equal to another.
    /// </summary>
    public static bool operator >=(Money left, Money right)
        => left.CompareTo(right) >= 0;

    #endregion

    #region Private Methods

    private void EnsureSameCurrency(Money other)
    {
        if (_currencyCode != other._currencyCode)
        {
            throw new InvalidOperationException(
                "Monetary operations require matching currency codes.");
        }
    }

    #endregion
}
