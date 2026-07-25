namespace Basket.API.Models;

public class Wishlist
{
    public string UserName { get; set; } = default!;
    public List<WishlistItem> Items { get; set; } = [];

    // Marten requires a parameterless constructor for document deserialization.
    public Wishlist()
    {
    }

    public Wishlist(string userName)
    {
        UserName = userName;
    }
}

public class WishlistItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public decimal Price { get; set; }
    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
}
