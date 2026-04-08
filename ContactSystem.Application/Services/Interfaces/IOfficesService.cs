using ContactSystem.Application.Dtos;

namespace ContactSystem.Application.Services.Interfaces
{
    public interface IOfficesService
    {
        Task<IReadOnlyCollection<OfficeDto>> GetOfficesAsync(CancellationToken cancellationToken = default);
    }
}