using System.ComponentModel.DataAnnotations;

namespace ContactSystem.Client.ViewModels;

public class ContactSearchVm
{
    public Guid? OfficeId { get; set; }

    public string? SearchTerm { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
