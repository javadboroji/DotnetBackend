namespace DotnetBackend.Application.Categories.Dtos;

public class CategoryFilterRequest
{
    public string? name { get; set; }

    public bool? isActive { get; set; }
}