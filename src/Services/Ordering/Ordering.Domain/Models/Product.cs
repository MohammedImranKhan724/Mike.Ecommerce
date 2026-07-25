using Ordering.Domain.Abstractions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Models;

/// <summary>
/// A lightweight local reference to a Catalog product (name/price snapshot at order time) —
/// Ordering never queries Catalog's database directly, it only needs enough to render an order.
/// </summary>
public class Product : Aggregate<ProductId>
{
    public string Name { get; private set; } = default!;
    public decimal Price { get; private set; }

    public static Product Create(ProductId id, string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Product { Id = id, Name = name, Price = price };
    }
}
