namespace BuildingBlocks.Messaging.Events;

public record PaymentApprovedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
    public string TransactionId { get; init; } = default!;
}

public record PaymentDeclinedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
    public string Reason { get; init; } = default!;
}

public record PaymentRefundedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
}
