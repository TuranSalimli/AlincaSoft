namespace AlincaSoftApi.Common;

public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];

    public PaginationMeta Meta { get; init; } = default!;
}

public class PaginationMeta
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; set; }

    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;
}
