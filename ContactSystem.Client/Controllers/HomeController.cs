using ContactSystem.Client.Models;
using ContactSystem.Client.Services.Interfaces;
using ContactSystem.Client.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ContactSystem.Client.Controllers;

public class HomeController : Controller
{
    private const int DefaultPage = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly ILogger<HomeController> _logger;
    private readonly IOfficesApiClient _officesApiClient;
    private readonly IContactsApiClient _contactsApiClient;

    public HomeController(
        ILogger<HomeController> logger,
        IOfficesApiClient officesApiClient,
        IContactsApiClient contactsApiClient)
    {
        _logger = logger;
        _officesApiClient = officesApiClient;
        _contactsApiClient = contactsApiClient;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Contacts([FromQuery] ContactSearchVm search, CancellationToken cancellationToken)
    {
        var model = new ContactsIndexVm
        {
            Search = NormalizeSearch(search)
        };

        try
        {
            model.Offices = await _officesApiClient.GetOfficesAsync(cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load offices.");
            model.ErrorMessage = "We couldn't load office locations. Please make sure the API is running and try again.";
            return View(model);
        }

        if (!model.Offices.Any())
        {
            model.ErrorMessage = "No office locations are currently available.";
            return View(model);
        }

        if (!model.Search.OfficeId.HasValue)
        {
            return View(model);
        }

        if (model.Offices.All(office => office.Id != model.Search.OfficeId.Value))
        {
            model.ErrorMessage = "The selected office is invalid.";
            model.Search.OfficeId = null;
            return View(model);
        }

        try
        {
            model.Results = await _contactsApiClient.GetContactsAsync(
                model.Search.OfficeId.Value,
                model.Search.SearchTerm,
                model.Search.Page,
                model.Search.PageSize,
                cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load contacts for office {OfficeId}.", model.Search.OfficeId);
            model.ErrorMessage = "We couldn't load contacts for the selected office. Please try again.";
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid contact search parameters received.");
            model.ErrorMessage = "The search request was invalid. Please adjust your filters and try again.";
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (exceptionFeature?.Error is not null)
        {
            _logger.LogError(
                exceptionFeature.Error,
                "Unhandled exception occurred while processing path {Path}.",
                exceptionFeature.Path);
        }

        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            Path = exceptionFeature?.Path,
            ErrorMessage = HttpContext.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .IsDevelopment()
                    ? exceptionFeature?.Error?.Message
                    : null
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult StatusCode(int code)
    {
        return View(code);
    }

    private static ContactSearchVm NormalizeSearch(ContactSearchVm search)
    {
        return new ContactSearchVm
        {
            OfficeId = search.OfficeId,
            SearchTerm = string.IsNullOrWhiteSpace(search.SearchTerm)
                ? null
                : search.SearchTerm.Trim(),
            Page = search.Page > 0 ? search.Page : DefaultPage,
            PageSize = search.PageSize switch
            {
                <= 0 => DefaultPageSize,
                > MaxPageSize => MaxPageSize,
                _ => search.PageSize
            }
        };
    }
}