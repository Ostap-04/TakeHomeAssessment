using Asp.Versioning;
using ContactSystem.Application.Dtos;
using ContactSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContactSystem.API.Controllers;

[Route("api/v{version:apiVersion}/offices")]
[ApiExplorerSettings(GroupName = "Offices")]
[ApiController]
[ApiVersion("1.0")]
public class OfficesController : ControllerBase
{
    private readonly IContactsService _contactsService;
    private readonly IOfficesService _officesService;

    public OfficesController(
        IContactsService contactsService,
        IOfficesService officesService)
    {
        _contactsService = contactsService;
        _officesService = officesService;
    }

    /// <summary>
    /// Retrieves all offices.
    /// </summary>
    /// <returns>A list of offices.</returns>
    /// <response code="200">Offices retrieved successfully.</response>
    /// <response code="500">If an internal server error occurs.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OfficeDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OfficeDto>>>> GetOffices(CancellationToken cancellation = default)
    {
        var offices = await _officesService.GetOfficesAsync(cancellation);

        return Ok(new ApiResponse<IReadOnlyCollection<OfficeDto>>(
            true,
            "Offices retrieved successfully.",
            offices,
            offices.Count));
    }

    /// <summary>
    /// Retrieves a paginated list of contacts for a specific office.
    /// </summary>
    /// <param name="officeId">The unique identifier of the office.</param>
    /// <param name="searchTerm">Optional search term to filter contacts by name or email.</param>
    /// <param name="page">The page number for pagination (default is 1).</param>
    /// <param name="pageSize">The number of records per page (default is 10, max is 100).</param>
    /// <returns>A paginated list of contacts for the specified office.</returns>
    /// <response code="200">Contacts retrieved successfully.</response>
    /// <response code="400">If the request parameters are invalid.</response>
    /// <response code="404">If the specified office is not found.</response>
    /// <response code="500">If an internal server error occurs.</response>
    [HttpGet("{officeId:guid}/contacts")]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<ContactDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ApiResponse<PagedResultDto<ContactDto>>>> GetContactsByOffice(
        [FromRoute] Guid officeId,
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellation = default)
    {
        var contacts = await _contactsService.GetContactsByOfficeAsync(officeId, searchTerm, page, pageSize, cancellation);

        return Ok(new ApiResponse<PagedResultDto<ContactDto>>(
            true,
            "Contacts retrieved successfully.",
            contacts,
            contacts.TotalCount));
    }
}
