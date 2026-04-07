using ContactSystem.Client.Models;

namespace ContactSystem.Client.ViewModels;

public class ContactsIndexVm
{
    public ContactSearchVm Search { get; set; } = new();

    public IReadOnlyCollection<OfficeVm> Offices { get; set; } = Array.Empty<OfficeVm>();

    public PagedResultVm<ContactVm> Results { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public bool HasResults => Results.Items is { Count: > 0 };

    public bool HasOfficeSelection => Search.OfficeId.HasValue;

    public bool ShowEmptyState =>
        HasOfficeSelection &&
        string.IsNullOrWhiteSpace(ErrorMessage) &&
        !HasResults;

    public int TotalPages =>
        Results.PageSize <= 0
            ? 0
            : (int)Math.Ceiling(Results.TotalCount / (double)Results.PageSize);

    public IReadOnlyCollection<PaginationLinkVm> PaginationLinks
    {
        get
        {
            if (TotalPages <= 0)
            {
                return Array.Empty<PaginationLinkVm>();
            }

            const int maxVisiblePages = 5;

            var startPage = Math.Max(1, Results.Page - 2);
            var endPage = Math.Min(TotalPages, startPage + maxVisiblePages - 1);

            if (endPage - startPage + 1 < maxVisiblePages)
            {
                startPage = Math.Max(1, endPage - maxVisiblePages + 1);
            }

            return Enumerable.Range(startPage, endPage - startPage + 1)
                .Select(page => new PaginationLinkVm
                {
                    PageNumber = page,
                    IsCurrentPage = page == Results.Page
                })
                .ToArray();
        }
    }
}