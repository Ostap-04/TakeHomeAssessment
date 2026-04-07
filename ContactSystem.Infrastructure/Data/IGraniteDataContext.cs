using ContactSystem.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactSystem.Infrastructure.Data;

public interface IGraniteDataContext
{
    DbSet<ContactEntity> Contacts { get; set; }

    DbSet<OfficeEntity> Offices { get; set; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}