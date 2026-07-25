namespace Search.API.Models;

public class ProductDocument
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public List<string> Category { get; set; } = [];
    public string ImageFile { get; set; } = default!;
    public string Brand { get; set; } = default!;
    public List<string> ImageUrls { get; set; } = [];
    public DateTime IndexedAtUtc { get; set; } = DateTime.UtcNow;
}
