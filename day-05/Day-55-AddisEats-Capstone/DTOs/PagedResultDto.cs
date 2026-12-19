namespace AddisEats.Api.DTOs;

public class PagedResultDto<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int Limit { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; init; }
}
