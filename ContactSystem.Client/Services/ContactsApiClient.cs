using System.Net;
using System.Net.Http.Json;
using ContactSystem.Client.Constants;
using ContactSystem.Client.Models;
using ContactSystem.Client.Services.Interfaces;

namespace ContactSystem.Client.Services;

public class ContactsApiClient : IContactsApiClient
{
    private readonly HttpClient _httpClient;

    public ContactsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PagedResultVm<ContactVm>> GetContactsAsync(
        Guid officeId,
        string? searchTerm,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (officeId == Guid.Empty)
        {
            throw new ArgumentException("Office ID is required.", nameof(officeId));
        }

        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than 0.");
        }

        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than 0.");
        }

        var queryParts = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            queryParts.Add($"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
        }

        var baseUri = ApiRoutes.Offices.GetContacts(officeId);
        var requestUri = $"{baseUri}?{string.Join("&", queryParts)}";

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new HttpRequestException("The selected office could not be found.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Unable to load contacts for the selected office. API returned status code {(int)response.StatusCode}.");
        }

        var payload = await response.Content.ReadFromJsonAsync<ApiResponseVm<PagedResultVm<ContactVm>>>(
            cancellationToken: cancellationToken);

        if (payload?.Data is null)
        {
            throw new HttpRequestException("The contacts response was empty or invalid.");
        }

        return payload.Data;
    }
}