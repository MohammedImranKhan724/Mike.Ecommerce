namespace Shopping.Web.Models;

public class ShoppingCartItemModel
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class ShoppingCartModel
{
    public string UserName { get; set; } = default!;
    public List<ShoppingCartItemModel> Items { get; set; } = [];
    public decimal TotalPrice { get; set; }
}

public record StoreBasketRequest(List<ShoppingCartItemModel> Items);

public record StoreBasketResult(string UserName);

public record CheckoutBasketResult(bool IsSuccess);

public class WishlistItemModel
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public decimal Price { get; set; }
    public DateTime AddedAtUtc { get; set; }
}

public class WishlistModel
{
    public string UserName { get; set; } = default!;
    public List<WishlistItemModel> Items { get; set; } = [];
}

public record AddToWishlistRequest(Guid ProductId, string ProductName, decimal Price);

public record BasketCheckoutRequest(
    Guid CustomerId,
    string FirstName,
    string LastName,
    string EmailAddress,
    string AddressLine,
    string Country,
    string State,
    string ZipCode,
    string CardName,
    string CardNumber,
    string Expiration,
    string Cvv,
    int PaymentMethod,
    string? PromoCode = null);
