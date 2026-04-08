using ContactSystem.Client.Models;

namespace ContactSystem.Client.Services.Interfaces;

public interface IContactsApiClient
{
    Task<PagedResultVm<ContactVm>> GetContactsAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}