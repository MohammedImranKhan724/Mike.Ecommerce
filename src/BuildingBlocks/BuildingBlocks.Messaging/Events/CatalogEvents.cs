namespace BuildingBlocks.Messaging.Events;

public record ProductCreatedEvent : IntegrationEvent
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = default!;
    public string Description { get; init; } = default!;
    public decimal Price { get; init; }
    public List<string> Category { get; init; } = [];
    public string ImageFile { get; init; } = default!;
    public string Brand { get; init; } = default!;
    public List<string> ImageUrls { get; init; } = [];
}

public record ProductUpdatedEvent : IntegrationEvent
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = default!;
    public string Description { get; init; } = default!;
    public decimal Price { get; init; }
    public List<string> Category { get; init; } = [];
    public string ImageFile { get; init; } = default!;
    public string Brand { get; init; } = default!;
    public List<string> ImageUrls { get; init; } = [];
}

public record ProductDeletedEvent : IntegrationEvent
{
    public Guid ProductId { get; init; }
}
