using ContactSystem.Application.Entities;
using ContactSystem.Infrastructure.Data;
using ContactSystem.Infrastructure.Data.Seeding;
using Microsoft.EntityFrameworkCore;

public class GraniteDataSeeder : IDataSeeder
{
    private readonly GraniteDataContext _context;

    public GraniteDataSeeder(GraniteDataContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        await _context.Database.EnsureCreatedAsync();

        if (await _context.Offices.AnyAsync() || await _context.Contacts.AnyAsync())
        {
            return;
        }

        var kyivOfficeId = Guid.NewGuid();
        var lvivOfficeId = Guid.NewGuid();
        var warsawOfficeId = Guid.NewGuid();
        var berlinOfficeId = Guid.NewGuid();
        var madridOfficeId = Guid.NewGuid();
        var newYorkOfficeId = Guid.NewGuid();

        var offices = new List<OfficeEntity>
    {
        new() { Id = kyivOfficeId, Name = "Kyiv Office" },
        new() { Id = lvivOfficeId, Name = "Lviv Office" },
        new() { Id = warsawOfficeId, Name = "Warsaw Office" },
        new() { Id = berlinOfficeId, Name = "Berlin Office" },
        new() { Id = madridOfficeId, Name = "Madrid Office" },
        new() { Id = newYorkOfficeId, Name = "New York Office" }
    };

        _context.Offices.AddRange(offices);

        var contacts = new List<ContactEntity>
    {
        CreateContact("Oleksandr", "Shevchenko", "oleksandr.shevchenko@granite.com", kyivOfficeId),
        CreateContact("Iryna", "Koval", "iryna.koval@granite.com", kyivOfficeId),

        CreateContact("Andrii", "Melnyk", "andrii.melnyk@granite.com", lvivOfficeId),
        CreateContact("Oksana", "Hrytsenko", "oksana.hrytsenko@granite.com", lvivOfficeId),
        CreateContact("Taras", "Bondar", "taras.bondar@granite.com", lvivOfficeId),

        CreateContact("Piotr", "Nowak", "piotr.nowak@granite.com", warsawOfficeId),
        CreateContact("Anna", "Kowalska", "anna.kowalska@granite.com", warsawOfficeId),

        CreateContact("Hans", "Muller", "hans.muller@granite.com", berlinOfficeId),
        CreateContact("Laura", "Schmidt", "laura.schmidt@granite.com", berlinOfficeId),
        CreateContact("Jonas", "Weber", "jonas.weber@granite.com", berlinOfficeId),

        CreateContact("Carlos", "Garcia", "carlos.garcia@granite.com", madridOfficeId),
        CreateContact("Maria", "Lopez", "maria.lopez@granite.com", madridOfficeId),

        CreateContact("John", "Smith", "john.smith@granite.com", newYorkOfficeId),
        CreateContact("Emily", "Johnson", "emily.johnson@granite.com", newYorkOfficeId),
        CreateContact("Michael", "Brown", "michael.brown@granite.com", newYorkOfficeId),
    };

        // Add cross-office relations (important for demo)
        contacts[0].ContactOffices!.Add(new ContactOfficeRelation
        {
            ContactId = contacts[0].Id,
            OfficeId = lvivOfficeId
        });

        contacts[5].ContactOffices!.Add(new ContactOfficeRelation
        {
            ContactId = contacts[5].Id,
            OfficeId = berlinOfficeId
        });

        contacts[10].ContactOffices!.Add(new ContactOfficeRelation
        {
            ContactId = contacts[10].Id,
            OfficeId = newYorkOfficeId
        });

        _context.Contacts.AddRange(contacts);

        await _context.SaveChangesAsync();
    }

    private static ContactEntity CreateContact(
        string firstName,
        string lastName,
        string email,
        Guid officeId)
    {
        var contactId = Guid.NewGuid();

        return new ContactEntity
        {
            Id = contactId,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            ContactOffices = new List<ContactOfficeRelation>
        {
            new()
            {
                ContactId = contactId,
                OfficeId = officeId
            }
        }
        };
    }
}