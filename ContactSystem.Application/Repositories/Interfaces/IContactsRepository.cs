using ContactSystem.Application.Entities;

namespace ContactSystem.Application.Repositories.Interfaces;

public interface IContactsRepository : IEntitiesRepository<ContactEntity, Guid>
{
    Task<(IReadOnlyCollection<ContactEntity> contacts, int totalCount)> SearchContactsAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}