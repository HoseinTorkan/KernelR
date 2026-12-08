namespace KernelR.Exceptions;

/// <summary>
/// Represents the base class for exceptions thrown by KernelR.
/// </summary>
/// <remarks>
/// Each exception contains a machine-readable code and a human-readable message.
/// Derived exception types can provide additional context for specific failure scenarios.
/// </remarks>
public class KernelRException : Exception
{
    /// <summary>
    /// Gets the code identifying the exception.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="KernelRException"/> class.
    /// </summary>
    /// <param name="code">The code identifying the exception.</param>
    /// <param name="message">The message describing the exception.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.
    /// </exception>
    public KernelRException(string code, string message)
        : base(message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);

        Code = code;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KernelRException"/> class
    /// with a specified code, message, and inner exception.
    /// </summary>
    /// <param name="code">The code identifying the exception.</param>
    /// <param name="message">The message describing the exception.</param>
    /// <param name="innerException">The exception that caused the current exception.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.
    /// </exception>
    public KernelRException(string code, string message, Exception innerException)
        : base(message, innerException)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);

        Code = code;
    }
}
