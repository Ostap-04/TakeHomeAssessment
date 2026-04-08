using AutoMapper;
using ContactSystem.Application.Dtos;
using ContactSystem.Application.Exceptions;
using ContactSystem.Application.Repositories.Interfaces;
using ContactSystem.Application.Services.Interfaces;

namespace ContactSystem.Application.Services;

public class ContactsService : IContactsService
{
    private const int DefaultPage = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly IContactsRepository _contactsRepository;
    private readonly IOfficesRepository _officesRepository;
    private readonly IMapper _mapper;

    public ContactsService(
        IContactsRepository contactsRepository,
        IOfficesRepository officesRepository,
        IMapper mapper)
    {
        _contactsRepository = contactsRepository;
        _officesRepository = officesRepository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<ContactDto>> GetContactsByOfficeAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (officeId == Guid.Empty)
        {
            throw new BadRequestException("Office id is required.");
        }

        if (!await _officesRepository.ExistsAsync(officeId, cancellationToken))
        {
            throw new NotFoundException($"Office '{officeId}' was not found.");
        }

        var normalizedSearchTerm = NormalizeSearchTerm(searchTerm);
        var normalizedPage = NormalizePage(page);
        var normalizedPageSize = NormalizePageSize(pageSize);

        var (contacts, totalCount) = await _contactsRepository.SearchContactsAsync(
            officeId,
            normalizedSearchTerm,
            normalizedPage,
            normalizedPageSize,
            cancellationToken);

        return new PagedResultDto<ContactDto>
        {
            Items = _mapper.Map<ContactDto[]>(contacts),
            TotalCount = totalCount,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };
    }

    private static string? NormalizeSearchTerm(string? searchTerm)
    {
        var normalized = searchTerm?.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
    }

    private static int NormalizePage(int page) => page < 1 ? DefaultPage : page;

    private static int NormalizePageSize(int pageSize)
    {
        if (pageSize < 1)
        {
            return DefaultPageSize;
        }

        return pageSize > MaxPageSize ? MaxPageSize : pageSize;
    }
}
