namespace BuildingBlocks.Messaging.Events;

public record InventoryReservedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public List<Guid> ReservedProductIds { get; init; } = [];
}

public record InventoryReservationFailedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public string Reason { get; init; } = default!;
}
