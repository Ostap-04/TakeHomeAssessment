using ContactSystem.Application.Entities;
using ContactSystem.Application.Repositories.Interfaces;
using ContactSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactSystem.Infrastructure.Repositories;

public class OfficesRepository : EntityRepository<OfficeEntity, Guid>, IOfficesRepository
{
    public OfficesRepository(IGraniteDataContext context) : base(context)
    {
    }

    public Task<bool> ExistsAsync(Guid officeId, CancellationToken cancellationToken)
    {
        return _dbSet.AnyAsync(office => office.Id == officeId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<OfficeEntity>> GetAllOrderedByNameAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .OrderBy(o => o.Name)
            .ToListAsync(cancellationToken);
    }
}
