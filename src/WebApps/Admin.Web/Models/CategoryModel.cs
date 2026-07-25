namespace Admin.Web.Models;

public class CategoryModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? Description { get; set; }
}

public record CreateCategoryRequest(string Name, string Slug, string? Description);

public record UpdateCategoryRequest(string Name, string Slug, string? Description);

public record CreateCategoryResponse(Guid Id);

public record CategoryWriteResult(bool IsSuccess);
