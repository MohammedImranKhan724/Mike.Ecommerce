namespace Ordering.Domain.Abstractions;

public interface IEntity
{
    DateTime CreatedAtUtc { get; }
    string? CreatedBy { get; }
    DateTime? LastModifiedAtUtc { get; }
    string? LastModifiedBy { get; }
}

public interface IEntity<T> : IEntity
{
    T Id { get; }
}
