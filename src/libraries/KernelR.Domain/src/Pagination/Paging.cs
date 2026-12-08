namespace KernelR.Pagination;

/// <summary>
/// Represents pagination, filtering, and sorting parameters for a query.
/// </summary>
public sealed class Paging
{
    /// <summary>
    /// Gets or sets the requested page number.
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of items per page.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Gets or sets the filters to apply to the query, if any.
    /// </summary>
    public Dictionary<string, object>? Filters { get; set; }

    /// <summary>
    /// Gets or sets the field used to sort the query results, if any.
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the sorting direction is ascending.
    /// </summary>
    /// <remarks>
    /// A value of <see langword="true"/> indicates ascending order,
    /// while <see langword="false"/> indicates descending order.
    /// </remarks>
    public bool IsAscending { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Paging"/> class
    /// with the specified page number and page size.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of items per page.</param>
    public Paging(int pageNumber, int pageSize)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        IsAscending = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Paging"/> class
    /// with the specified page number, page size, and filters.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of items per page.</param>
    /// <param name="filters">The filters to apply to the query, if any.</param>
    public Paging(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        : this(pageNumber, pageSize)
    {
        Filters = filters;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Paging"/> class
    /// with the specified page number, page size, and sorting options.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of items per page.</param>
    /// <param name="sortBy">The field used to sort the query results, if any.</param>
    /// <param name="isAscending">
    /// <see langword="true"/> to sort in ascending order;
    /// <see langword="false"/> to sort in descending order.
    /// </param>
    public Paging(int pageNumber, int pageSize, string? sortBy, bool isAscending = true)
        : this(pageNumber, pageSize)
    {
        SortBy = sortBy;
        IsAscending = isAscending;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Paging"/> class
    /// with the specified page number, page size, filters, and sorting options.
    /// </summary>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The maximum number of items per page.</param>
    /// <param name="filters">The filters to apply to the query, if any.</param>
    /// <param name="sortBy">The field used to sort the query results, if any.</param>
    /// <param name="isAscending">
    /// <see langword="true"/> to sort in ascending order;
    /// <see langword="false"/> to sort in descending order.
    /// </param>
    public Paging(int pageNumber, int pageSize, Dictionary<string, object>? filters, string? sortBy, bool isAscending = true)
        : this(pageNumber, pageSize, filters)
    {
        SortBy = sortBy;
        IsAscending = isAscending;
    }
}
