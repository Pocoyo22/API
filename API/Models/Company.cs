using System.ComponentModel.DataAnnotations;

namespace JobsApi.Models;

public class Company
{
    [Required]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    [Required, EmailAddress]
    public string ContactEmail { get; set; } = "";

    public string? ContactPhone { get; set; }
}