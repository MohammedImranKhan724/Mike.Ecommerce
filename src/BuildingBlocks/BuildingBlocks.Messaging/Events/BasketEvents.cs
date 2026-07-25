namespace BuildingBlocks.Messaging.Events;

public record BasketCheckoutedEvent : IntegrationEvent
{
    public Guid CustomerId { get; init; }
    public string UserName { get; init; } = default!;
    public decimal TotalPrice { get; init; }

    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string EmailAddress { get; init; } = default!;
    public string AddressLine { get; init; } = default!;
    public string Country { get; init; } = default!;
    public string State { get; init; } = default!;
    public string ZipCode { get; init; } = default!;

    public string CardName { get; init; } = default!;
    public string CardNumber { get; init; } = default!;
    public string Expiration { get; init; } = default!;
    public string Cvv { get; init; } = default!;
    public int PaymentMethod { get; init; }

    public List<BasketCheckoutItem> Items { get; init; } = [];

    public string? PromoCode { get; init; }
    public decimal DiscountAmount { get; init; }
}

public record BasketCheckoutItem(Guid ProductId, string ProductName, int Quantity, decimal Price);
