using ContactSystem.Application.Entities;
using ContactSystem.Application.Repositories.Interfaces;
using ContactSystem.Infrastructure.Data;
using ContactSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

public class ContactsRepository : EntityRepository<ContactEntity, Guid>, IContactsRepository
{
    public ContactsRepository(IGraniteDataContext context) : base(context)
    {
    }

    public async Task<(IReadOnlyCollection<ContactEntity> contacts, int totalCount)> SearchContactsAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize, 
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(contact => contact.ContactOffices!.Any(contactOffice => contactOffice.OfficeId == officeId));

        var normalizedSearchTerm = searchTerm?.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(normalizedSearchTerm))
        {
            query = query.Where(contact =>
                contact.FirstName.ToLower().Contains(normalizedSearchTerm) ||
                contact.LastName.ToLower().Contains(normalizedSearchTerm) ||
                (contact.FirstName + " " + contact.LastName).ToLower().Contains(normalizedSearchTerm) ||
                contact.Email.ToLower().Contains(normalizedSearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var contacts = await query
            .OrderBy(contact => contact.LastName)
            .ThenBy(contact => contact.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (contacts, totalCount);
    }
}
