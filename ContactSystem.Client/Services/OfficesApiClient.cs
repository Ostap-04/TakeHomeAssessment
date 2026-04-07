using System.Net.Http.Json;
using ContactSystem.Client.Constants;
using ContactSystem.Client.Models;
using ContactSystem.Client.Services.Interfaces;

namespace ContactSystem.Client.Services;

public class OfficesApiClient : IOfficesApiClient
{
    private readonly HttpClient _httpClient;

    public OfficesApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyCollection<OfficeVm>> GetOfficesAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(ApiRoutes.Offices.GetAll, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Unable to load office locations. API returned status code {(int)response.StatusCode}.");
        }

        var payload = await response.Content.ReadFromJsonAsync<ApiResponseVm<IReadOnlyCollection<OfficeVm>>>(
            cancellationToken: cancellationToken);

        if (payload?.Data is null)
        {
            throw new HttpRequestException("The offices response was empty or invalid.");
        }

        return payload.Data;
    }
}