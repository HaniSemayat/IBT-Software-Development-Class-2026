namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Standard envelope for paginated API collection responses.
/// </summary>
public record PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> data, int page,
        int pageSize, int total)
    {
        Data = data;
        Page = page;
        PageSize = pageSize;
        Total = total;
    }

    /// <summary>Items returned on the current page.</summary>
    /// <example>[{"id":1,"name":"Habesha Kitchen","area":"Bole","deliveryFeeEtb":45.00}]</example>
    public IReadOnlyList<T> Data { get; init; }

    /// <summary>Current page number, starting at 1.</summary>
    /// <example>1</example>
    public int Page { get; init; }

    /// <summary>Maximum number of items requested per page.</summary>
    /// <example>10</example>
    public int PageSize { get; init; }

    /// <summary>Total number of matching items across all pages.</summary>
    /// <example>12</example>
    public int Total { get; init; }
}

