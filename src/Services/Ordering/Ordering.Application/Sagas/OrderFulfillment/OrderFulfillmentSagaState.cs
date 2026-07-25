using MassTransit;

namespace Ordering.Application.Sagas.OrderFulfillment;

/// <summary>
/// Persisted saga instance — one row per order fulfillment workflow. Tracks orchestration state
/// only; the Order aggregate's own OrderStatus is updated separately by dedicated integration-event
/// consumers reacting to the same events this saga reacts to (see Orders/EventHandlers/Integration).
/// </summary>
public class OrderFulfillmentSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = default!;

    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerEmail { get; set; } = default!;
    public string CustomerName { get; set; } = default!;
    public decimal TotalAmount { get; set; }

    /// <summary>JSON-serialized List&lt;BuildingBlocks.Messaging.Commands.InventoryLine&gt; — kept
    /// as a flat string so the saga persistence model doesn't need its own EF-mapped child table.</summary>
    public string LinesJson { get; set; } = "[]";

    public string? FailureReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public byte[]? RowVersion { get; set; }
}
