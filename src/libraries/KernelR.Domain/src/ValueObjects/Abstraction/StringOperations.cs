using System.Diagnostics.CodeAnalysis;

namespace KernelR.Domain.ValueObjects.Abstraction;

internal static class StringOperations
{
    #region Comparison

    internal static bool Equals(string value, string other)
        => string.Equals(value, other, StringComparison.Ordinal);

    internal static bool Equals(
        string value,
        string other,
        StringComparison comparisonType)
        => string.Equals(value, other, comparisonType);

    internal static int Compare(string value, string other)
        => string.Compare(value, other, StringComparison.Ordinal);

    internal static int Compare(
        string value,
        string other,
        StringComparison comparisonType)
        => string.Compare(value, other, comparisonType);

    internal static int CompareOrdinal(string value, string other)
        => string.CompareOrdinal(value, other);

    #endregion

    #region Contains

    internal static bool Contains(string value, char character)
        => value.Contains(character);

    internal static bool Contains(string value, string searchValue)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.Contains(searchValue, StringComparison.Ordinal);
    }

    internal static bool Contains(
        string value,
        string searchValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.Contains(searchValue, comparisonType);
    }

    internal static bool Contains(string value, ReadOnlySpan<char> searchValue)
    => value.AsSpan().Contains(searchValue, StringComparison.Ordinal);

    internal static bool Contains(
        string value,
        ReadOnlySpan<char> searchValue,
        StringComparison comparisonType)
        => value.AsSpan().Contains(searchValue, comparisonType);
    #endregion

    #region StartsWith

    internal static bool StartsWith(string value, char character)
        => value.StartsWith(character);

    internal static bool StartsWith(string value, string searchValue)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().StartsWith(
            searchValue.AsSpan(),
            StringComparison.Ordinal);
    }

    internal static bool StartsWith(
        string value,
        string searchValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().StartsWith(
            searchValue.AsSpan(),
            comparisonType);
    }

    internal static bool StartsWith(string value, ReadOnlySpan<char> searchValue)
        => value.AsSpan().StartsWith(searchValue);

    internal static bool StartsWith(
        string value,
        ReadOnlySpan<char> searchValue,
        StringComparison comparisonType)
        => value.AsSpan().StartsWith(searchValue, comparisonType);

    #endregion

    #region EndsWith

    internal static bool EndsWith(string value, char character)
        => value.EndsWith(character);

    internal static bool EndsWith(string value, string searchValue)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().EndsWith(
            searchValue.AsSpan(),
            StringComparison.Ordinal);
    }

    internal static bool EndsWith(
        string value,
        string searchValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().EndsWith(
            searchValue.AsSpan(),
            comparisonType);
    }

    internal static bool EndsWith(string value, ReadOnlySpan<char> searchValue)
        => value.AsSpan().EndsWith(searchValue);

    internal static bool EndsWith(
        string value,
        ReadOnlySpan<char> searchValue,
        StringComparison comparisonType)
        => value.AsSpan().EndsWith(searchValue, comparisonType);

    #endregion

    #region IndexOf

    internal static int IndexOf(string value, char character)
        => value.IndexOf(character);

    internal static int IndexOf(string value, char character, int startIndex)
        => value.IndexOf(character, startIndex);

    internal static int IndexOf(
        string value,
        char character,
        int startIndex,
        int count)
        => value.IndexOf(character, startIndex, count);

    internal static int IndexOf(string value, string searchValue)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().IndexOf(
            searchValue.AsSpan(),
            StringComparison.Ordinal);
    }

    internal static int IndexOf(
        string value,
        string searchValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().IndexOf(
            searchValue.AsSpan(),
            comparisonType);
    }

    internal static int IndexOf(
        string value,
        string searchValue,
        int startIndex)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.IndexOf(
            searchValue,
            startIndex,
            StringComparison.Ordinal);
    }

    internal static int IndexOf(
        string value,
        string searchValue,
        int startIndex,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.IndexOf(
            searchValue,
            startIndex,
            comparisonType);
    }

    internal static int IndexOf(
        string value,
        string searchValue,
        int startIndex,
        int count)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.IndexOf(
            searchValue,
            startIndex,
            count,
            StringComparison.Ordinal);
    }

    internal static int IndexOf(
        string value,
        string searchValue,
        int startIndex,
        int count,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.IndexOf(
            searchValue,
            startIndex,
            count,
            comparisonType);
    }

    internal static int IndexOf(string value, ReadOnlySpan<char> searchValue)
        => value.AsSpan().IndexOf(searchValue);

    internal static int IndexOf(
        string value,
        ReadOnlySpan<char> searchValue,
        StringComparison comparisonType)
        => value.AsSpan().IndexOf(searchValue, comparisonType);

    #endregion

    #region LastIndexOf

    internal static int LastIndexOf(string value, char character)
        => value.LastIndexOf(character);

    internal static int LastIndexOf(
        string value,
        char character,
        int startIndex)
        => value.LastIndexOf(character, startIndex);

    internal static int LastIndexOf(
        string value,
        char character,
        int startIndex,
        int count)
        => value.LastIndexOf(character, startIndex, count);

    internal static int LastIndexOf(string value, string searchValue)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().LastIndexOf(
            searchValue.AsSpan(),
            StringComparison.Ordinal);
    }

    internal static int LastIndexOf(
        string value,
        string searchValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.AsSpan().LastIndexOf(
            searchValue.AsSpan(),
            comparisonType);
    }

    internal static int LastIndexOf(
        string value,
        string searchValue,
        int startIndex)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.LastIndexOf(
            searchValue,
            startIndex,
            StringComparison.Ordinal);
    }

    internal static int LastIndexOf(
        string value,
        string searchValue,
        int startIndex,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.LastIndexOf(
            searchValue,
            startIndex,
            comparisonType);
    }

    internal static int LastIndexOf(
        string value,
        string searchValue,
        int startIndex,
        int count)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.LastIndexOf(
            searchValue,
            startIndex,
            count,
            StringComparison.Ordinal);
    }

    internal static int LastIndexOf(
        string value,
        string searchValue,
        int startIndex,
        int count,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(searchValue);

        return value.LastIndexOf(
            searchValue,
            startIndex,
            count,
            comparisonType);
    }

    internal static int LastIndexOf(
        string value,
        ReadOnlySpan<char> searchValue)
        => value.AsSpan().LastIndexOf(searchValue);

    internal static int LastIndexOf(
        string value,
        ReadOnlySpan<char> searchValue,
        StringComparison comparisonType)
        => value.AsSpan().LastIndexOf(searchValue, comparisonType);

    #endregion

    #region IndexOfAny

    internal static int IndexOfAny(string value, char[] anyOf)
        => value.IndexOfAny(anyOf);

    internal static int IndexOfAny(
        string value,
        char[] anyOf,
        int startIndex)
        => value.IndexOfAny(anyOf, startIndex);

    internal static int IndexOfAny(
        string value,
        char[] anyOf,
        int startIndex,
        int count)
        => value.IndexOfAny(anyOf, startIndex, count);

    internal static int IndexOfAny(
        string value,
        ReadOnlySpan<char> anyOf)
        => value.AsSpan().IndexOfAny(anyOf);

    #endregion

    #region LastIndexOfAny

    internal static int LastIndexOfAny(string value, char[] anyOf)
        => value.LastIndexOfAny(anyOf);

    internal static int LastIndexOfAny(
        string value,
        char[] anyOf,
        int startIndex)
        => value.LastIndexOfAny(anyOf, startIndex);

    internal static int LastIndexOfAny(
        string value,
        char[] anyOf,
        int startIndex,
        int count)
        => value.LastIndexOfAny(anyOf, startIndex, count);

    internal static int LastIndexOfAny(
        string value,
        ReadOnlySpan<char> anyOf)
        => value.AsSpan().LastIndexOfAny(anyOf);

    #endregion

    #region Substring

    internal static string Substring(string value, int startIndex)
        => value[startIndex..];

    internal static string Substring(
        string value,
        int startIndex,
        int length)
        => value.Substring(startIndex, length);

    internal static string Slice(string value, int startIndex)
        => value.AsSpan(startIndex).ToString();

    internal static string Slice(
        string value,
        int startIndex,
        int length)
        => value.AsSpan(startIndex, length).ToString();

    #endregion

    #region Padding

    internal static string PadLeft(string value, int totalWidth)
        => value.PadLeft(totalWidth);

    internal static string PadLeft(
        string value,
        int totalWidth,
        char paddingCharacter)
        => value.PadLeft(totalWidth, paddingCharacter);

    internal static string PadRight(string value, int totalWidth)
        => value.PadRight(totalWidth);

    internal static string PadRight(
        string value,
        int totalWidth,
        char paddingCharacter)
        => value.PadRight(totalWidth, paddingCharacter);

    #endregion

    #region Trimming

    internal static string Trim(string value)
        => value.Trim();

    internal static string Trim(string value, char[]? trimCharacters)
        => value.Trim(trimCharacters);

    internal static string TrimStart(string value)
        => value.TrimStart();

    internal static string TrimStart(string value, char[]? trimCharacters)
        => value.TrimStart(trimCharacters);

    internal static string TrimEnd(string value)
        => value.TrimEnd();

    internal static string TrimEnd(string value, char[]? trimCharacters)
        => value.TrimEnd(trimCharacters);

    #endregion

    #region Replace

    internal static string Replace(
        string value,
        char oldCharacter,
        char newCharacter)
        => value.Replace(oldCharacter, newCharacter);

    internal static string Replace(
        string value,
        string oldValue,
        string? newValue)
    {
        ArgumentNullException.ThrowIfNull(oldValue);

        return value.Replace(
            oldValue,
            newValue,
            StringComparison.Ordinal);
    }

    internal static string Replace(
        string value,
        string oldValue,
        string? newValue,
        StringComparison comparisonType)
    {
        ArgumentNullException.ThrowIfNull(oldValue);

        return value.Replace(oldValue, newValue, comparisonType);
    }

    #endregion

    #region Insert and Remove

    internal static string Insert(
        string value,
        int startIndex,
        string valueToInsert)
        => value.Insert(startIndex, valueToInsert);

    internal static string Remove(string value, int startIndex)
        => value[..startIndex];

    internal static string Remove(
        string value,
        int startIndex,
        int count)
        => value.Remove(startIndex, count);

    #endregion

    #region Character Conversion

    internal static char[] ToCharArray(string value)
        => value.ToCharArray();

    internal static char[] ToCharArray(
        string value,
        int startIndex,
        int length)
        => value.ToCharArray(startIndex, length);

    internal static string ToLowerInvariant(string value)
        => value.ToLowerInvariant();

    internal static string ToUpperInvariant(string value)
        => value.ToUpperInvariant();

    #endregion

    #region Copy

    internal static bool TryCopyTo(
        string value,
        Span<char> destination)
        => value.AsSpan().TryCopyTo(destination);

    internal static void CopyTo(
        string value,
        Span<char> destination)
        => value.AsSpan().CopyTo(destination);

    internal static void CopyTo(
        string value,
        int sourceIndex,
        char[] destination,
        int destinationIndex,
        int count)
        => value.CopyTo(sourceIndex, destination, destinationIndex, count);

    #endregion

    #region Span

    internal static ReadOnlySpan<char> AsSpan(string value)
        => value.AsSpan();

    internal static ReadOnlySpan<char> AsSpan(
        string value,
        int startIndex)
        => value.AsSpan(startIndex);

    internal static ReadOnlySpan<char> AsSpan(
        string value,
        int startIndex,
        int length)
        => value.AsSpan(startIndex, length);

    #endregion

    #region Memory

    internal static ReadOnlyMemory<char> AsMemory(string value)
        => value.AsMemory();

    internal static ReadOnlyMemory<char> AsMemory(
        string value,
        int startIndex)
        => value.AsMemory(startIndex);

    internal static ReadOnlyMemory<char> AsMemory(
        string value,
        int startIndex,
        int length)
        => value.AsMemory(startIndex, length);

    #endregion

    #region Validation

    internal static bool IsNullOrEmpty([NotNullWhen(false)] string? value)
        => string.IsNullOrEmpty(value);

    internal static bool IsNullOrWhiteSpace([NotNullWhen(false)] string? value)
        => string.IsNullOrWhiteSpace(value);

    #endregion

    internal static int GetHashCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return StringComparer.Ordinal.GetHashCode(value);
    }
}
