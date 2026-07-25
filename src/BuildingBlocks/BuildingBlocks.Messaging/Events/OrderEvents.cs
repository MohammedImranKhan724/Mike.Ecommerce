namespace BuildingBlocks.Messaging.Events;

public record OrderCreatedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerEmail { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public decimal TotalAmount { get; init; }
    public List<OrderLine> Lines { get; init; } = [];
}

public record OrderLine(Guid ProductId, int Quantity, decimal Price);

public record OrderShippedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
}

public record OrderCancelledEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerEmail { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public string Reason { get; init; } = default!;
}

public record OrderCompletedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerEmail { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
}
