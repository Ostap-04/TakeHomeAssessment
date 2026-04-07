using ContactSystem.Application.Dtos;

namespace ContactSystem.Application.Services.Interfaces;

public interface IContactsService
{
    Task<PagedResultDto<ContactDto>> GetContactsByOfficeAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
