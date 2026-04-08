using ContactSystem.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactSystem.Infrastructure.Data;

public class GraniteDataContext : DbContext, IGraniteDataContext
{
    public GraniteDataContext()
    {
    }

    public GraniteDataContext(DbContextOptions options) : base(options)
    {
    }


    public DbSet<ContactEntity> Contacts { get; set; } = null!;

    public DbSet<OfficeEntity> Offices { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GraniteDataContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    private void SetAuditFields()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is not Entity<Guid> entity)
            {
                continue;
            }

            if (entry.State == EntityState.Added)
            {
                if (entity.Id == Guid.Empty)
                {
                    entity.Id = Guid.NewGuid();
                }

                entity.CreatedTime = utcNow;
                entity.UpdatedTime = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(Entity<Guid>.CreatedTime)).IsModified = false;
                entity.UpdatedTime = utcNow;
            }
        }
    }
}