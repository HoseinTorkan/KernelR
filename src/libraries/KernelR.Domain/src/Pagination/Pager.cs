namespace KernelR.Pagination;

/// <summary>
/// Represents a paginated collection of items along with pagination,
/// filtering, and sorting information.
/// </summary>
/// <typeparam name="T">The type of items contained in the paginated result.</typeparam>
public sealed class Pager<T>
{
    /// <summary>
    /// Gets the items contained in the current page.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// Gets the pagination information for the current result.
    /// </summary>
    public Pagination Pagination { get; }

    /// <summary>
    /// Gets the filters applied to the query, if any.
    /// </summary>
    public Dictionary<string, object>? Filters { get; }

    /// <summary>
    /// Gets the field used to sort the items, if any.
    /// </summary>
    public string? SortBy { get; }

    /// <summary>
    /// Gets a value indicating whether the sorting direction is ascending.
    /// </summary>
    /// <remarks>
    /// A value of <see langword="true"/> indicates ascending order,
    /// while <see langword="false"/> indicates descending order.
    /// </remarks>
    public bool IsAscending { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Pager{T}"/> class
    /// with the specified items and pagination information.
    /// </summary>
    /// <param name="items">The items contained in the current page.</param>
    /// <param name="pagination">The pagination information.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="items"/> or <paramref name="pagination"/> is <see langword="null"/>.
    /// </exception>
    public Pager(IEnumerable<T> items, Pagination pagination)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(pagination);

        Items = Array.AsReadOnly(items.ToArray());
        Pagination = pagination;
        IsAscending = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Pager{T}"/> class
    /// with the specified items, pagination information, and filters.
    /// </summary>
    /// <param name="items">The items contained in the current page.</param>
    /// <param name="pagination">The pagination information.</param>
    /// <param name="filters">The filters applied to the query, if any.</param>
    public Pager(IEnumerable<T> items, Pagination pagination, Dictionary<string, object>? filters)
        : this(items, pagination)
    {
        Filters = filters;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Pager{T}"/> class
    /// with the specified items, pagination information, and sorting options.
    /// </summary>
    /// <param name="items">The items contained in the current page.</param>
    /// <param name="pagination">The pagination information.</param>
    /// <param name="sortBy">The field used to sort the items, if any.</param>
    /// <param name="isAscending">
    /// <see langword="true"/> to sort in ascending order;
    /// <see langword="false"/> to sort in descending order.
    /// </param>
    public Pager(IEnumerable<T> items, Pagination pagination, string? sortBy, bool isAscending = true)
        : this(items, pagination)
    {
        SortBy = sortBy;
        IsAscending = isAscending;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Pager{T}"/> class
    /// with the specified items, pagination information, filters, and sorting options.
    /// </summary>
    /// <param name="items">The items contained in the current page.</param>
    /// <param name="pagination">The pagination information.</param>
    /// <param name="filters">The filters applied to the query, if any.</param>
    /// <param name="sortBy">The field used to sort the items, if any.</param>
    /// <param name="isAscending">
    /// <see langword="true"/> to sort in ascending order;
    /// <see langword="false"/> to sort in descending order.
    /// </param>
    public Pager(
        IEnumerable<T> items,
        Pagination pagination,
        Dictionary<string, object>? filters,
        string? sortBy,
        bool isAscending = true)
        : this(items, pagination, filters)
    {
        SortBy = sortBy;
        IsAscending = isAscending;
    }
}
