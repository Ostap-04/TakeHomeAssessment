using ContactSystem.Application.Entities;

namespace ContactSystem.Application.Repositories.Interfaces;

public interface IOfficesRepository : IEntitiesRepository<OfficeEntity, Guid>
{
    Task<bool> ExistsAsync(Guid officeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OfficeEntity>> GetAllOrderedByNameAsync(
        CancellationToken cancellationToken = default);
}
