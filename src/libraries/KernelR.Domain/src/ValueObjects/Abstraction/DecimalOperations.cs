namespace KernelR.Domain.ValueObjects.Abstraction;

internal static class DecimalOperations
{
    internal static decimal Add(decimal left, decimal right)
        => left + right;

    internal static decimal Subtract(decimal left, decimal right)
        => left - right;

    internal static decimal Multiply(decimal value, decimal multiplier)
        => value * multiplier;

    internal static decimal Divide(decimal value, decimal divisor)
        => value / divisor;

    internal static decimal Negate(decimal value)
        => -value;

    internal static decimal Abs(decimal value)
        => decimal.Abs(value);

    internal static decimal Round(
        decimal value,
        int decimals,
        MidpointRounding mode)
        => decimal.Round(value, decimals, mode);
}
