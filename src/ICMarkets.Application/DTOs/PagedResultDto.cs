namespace ICMarkets.Application.DTOs;

public record PagedResultDto<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public PaginationDto Pagination { get; init; } = null!;
}