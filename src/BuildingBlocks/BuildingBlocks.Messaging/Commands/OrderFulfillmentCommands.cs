namespace BuildingBlocks.Messaging.Commands;

// Direct instructions sent by the OrderFulfillment saga to downstream services —
// deliberately not IntegrationEvents (they're commands, not facts about something that happened).

// Payment.API is a mock gateway (no real processor integration), so it only needs amount/order
// context to decide approve-vs-decline — no card data flows through the bus.
public record ProcessPaymentCommand(Guid OrderId, Guid CustomerId, decimal Amount);

public record RefundPaymentCommand(Guid OrderId, decimal Amount);

public record ReserveInventoryCommand(Guid OrderId, List<InventoryLine> Lines);

public record InventoryLine(Guid ProductId, int Quantity);

public record ShipOrderCommand(Guid OrderId, Guid CustomerId);

public record SendNotificationCommand(Guid CustomerId, string CustomerEmail, string Subject, string Message);
