namespace JobsApi.Models;

public class Job
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Salary { get; set; } = string.Empty;

    public Company Company { get; set; } = new();
}