using System.ComponentModel.DataAnnotations;

namespace ContactSystem.Client.Configuration;

public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;
}
