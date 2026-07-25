namespace BuildingBlocks.Messaging.Events;

public abstract record IntegrationEvent
{
    protected IntegrationEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }

    public Guid Id { get; init; }

    public DateTime OccurredOn { get; init; }

    public string EventType => GetType().AssemblyQualifiedName!;
}
