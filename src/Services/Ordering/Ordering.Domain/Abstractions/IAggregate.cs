namespace Ordering.Domain.Abstractions;

public interface IAggregate : IEntity
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

public interface IAggregate<T> : IAggregate, IEntity<T>;
