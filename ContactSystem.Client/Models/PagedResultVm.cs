namespace ContactSystem.Client.Models;

public class PagedResultVm<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = [];

    public int TotalCount { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
