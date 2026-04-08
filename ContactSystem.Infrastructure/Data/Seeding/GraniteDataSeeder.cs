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

        var contacts = new List<ContactEntity>();

        contacts.AddRange(CreateContactsForOffice(kyivOfficeId, "Kyiv", 53));
        contacts.AddRange(CreateContactsForOffice(lvivOfficeId, "Lviv", 27));
        contacts.AddRange(CreateContactsForOffice(warsawOfficeId, "Warsaw", 18));
        contacts.AddRange(CreateContactsForOffice(berlinOfficeId, "Berlin", 21));
        contacts.AddRange(CreateContactsForOffice(madridOfficeId, "Madrid", 14));
        contacts.AddRange(CreateContactsForOffice(newYorkOfficeId, "NewYork", 25));

        // A few predictable contacts for manual search testing
        contacts.Add(CreateContact("Oleksandr", "Shevchenko", "oleksandr.shevchenko@granite.com", kyivOfficeId));
        contacts.Add(CreateContact("Iryna", "Koval", "iryna.koval@granite.com", kyivOfficeId));
        contacts.Add(CreateContact("Andrii", "Melnyk", "andrii.melnyk@granite.com", lvivOfficeId));
        contacts.Add(CreateContact("Anna", "Kowalska", "anna.kowalska@granite.com", warsawOfficeId));
        contacts.Add(CreateContact("Hans", "Muller", "hans.muller@granite.com", berlinOfficeId));
        contacts.Add(CreateContact("Maria", "Lopez", "maria.lopez@granite.com", madridOfficeId));
        contacts.Add(CreateContact("John", "Smith", "john.smith@granite.com", newYorkOfficeId));

        // Cross-office relations for demo/testing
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

    private static IEnumerable<ContactEntity> CreateContactsForOffice(
        Guid officeId,
        string officePrefix,
        int count)
    {
        var firstNames = new[]
        {
            "Oleksandr", "Iryna", "Andrii", "Oksana", "Taras",
            "Anna", "Piotr", "Hans", "Laura", "Jonas",
            "Carlos", "Maria", "John", "Emily", "Michael",
            "Natalia", "Roman", "Sofia", "Dmytro", "Kateryna"
        };

        var lastNames = new[]
        {
            "Shevchenko", "Koval", "Melnyk", "Hrytsenko", "Bondar",
            "Nowak", "Kowalska", "Muller", "Schmidt", "Weber",
            "Garcia", "Lopez", "Smith", "Johnson", "Brown",
            "Taylor", "Anderson", "Martinez", "Davis", "Wilson"
        };

        var contacts = new List<ContactEntity>();

        for (int i = 1; i <= count; i++)
        {
            var firstName = firstNames[(i - 1) % firstNames.Length];
            var lastName = lastNames[(i - 1) % lastNames.Length];
            var email = $"{firstName.ToLower()}.{lastName.ToLower()}.{officePrefix.ToLower()}{i}@granite.com";

            contacts.Add(CreateContact(firstName, lastName, email, officeId));
        }

        return contacts;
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