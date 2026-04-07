using ContactSystem.Client.Models;

namespace ContactSystem.Client.Services.Interfaces;

public interface IOfficesApiClient
{
    Task<IReadOnlyCollection<OfficeVm>> GetOfficesAsync(
        CancellationToken cancellationToken = default);
}