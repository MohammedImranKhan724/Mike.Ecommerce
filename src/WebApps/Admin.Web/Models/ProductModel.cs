namespace Admin.Web.Models;

public class ProductModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public List<string> Category { get; set; } = [];
    public string Description { get; set; } = default!;
    public string ImageFile { get; set; } = default!;
    public decimal Price { get; set; }
    public string Brand { get; set; } = default!;
    public List<string> ImageUrls { get; set; } = [];
    public List<Guid> CategoryIds { get; set; } = [];
    public double RatingAverage { get; set; }
    public int RatingCount { get; set; }
}

public record CreateProductRequest(
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string? Brand,
    List<string>? ImageUrls,
    List<Guid>? CategoryIds);

public record UpdateProductRequest(
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string? Brand,
    List<string>? ImageUrls,
    List<Guid>? CategoryIds);

public record CreateProductResponse(Guid Id);

public record ProductWriteResult(bool IsSuccess);
