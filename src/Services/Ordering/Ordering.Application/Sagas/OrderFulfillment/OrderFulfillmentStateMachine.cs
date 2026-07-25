using System.Text.Json;
using BuildingBlocks.Messaging.Commands;
using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace Ordering.Application.Sagas.OrderFulfillment;

/// <summary>
/// Orchestrates the post-checkout workflow: Order created -> Payment -> Inventory reservation ->
/// (ship + notify). Includes an explicit compensation path: if payment succeeds but inventory
/// reservation subsequently fails, the saga issues a RefundPaymentCommand before cancelling —
/// undoing the one side effect that already happened, rather than just failing silently.
/// </summary>
public class OrderFulfillmentStateMachine : MassTransitStateMachine<OrderFulfillmentSagaState>
{
    public State AwaitingPayment { get; private set; } = default!;
    public State AwaitingInventoryReservation { get; private set; } = default!;
    public State Completed { get; private set; } = default!;
    public State Cancelled { get; private set; } = default!;

    public Event<OrderCreatedEvent> OrderCreated { get; private set; } = default!;
    public Event<PaymentApprovedEvent> PaymentApproved { get; private set; } = default!;
    public Event<PaymentDeclinedEvent> PaymentDeclined { get; private set; } = default!;
    public Event<InventoryReservedEvent> InventoryReserved { get; private set; } = default!;
    public Event<InventoryReservationFailedEvent> InventoryReservationFailed { get; private set; } = default!;

    public OrderFulfillmentStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => OrderCreated, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => PaymentApproved, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => PaymentDeclined, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => InventoryReserved, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => InventoryReservationFailed, x => x.CorrelateById(context => context.Message.OrderId));

        Initially(
            When(OrderCreated)
                .Then(context =>
                {
                    context.Saga.OrderId = context.Message.OrderId;
                    context.Saga.CustomerId = context.Message.CustomerId;
                    context.Saga.CustomerEmail = context.Message.CustomerEmail;
                    context.Saga.CustomerName = context.Message.CustomerName;
                    context.Saga.TotalAmount = context.Message.TotalAmount;
                    context.Saga.LinesJson = JsonSerializer.Serialize(context.Message.Lines
                        .Select(l => new InventoryLine(l.ProductId, l.Quantity))
                        .ToList());
                })
                .TransitionTo(AwaitingPayment)
                .Publish(context => new ProcessPaymentCommand(context.Saga.OrderId, context.Saga.CustomerId, context.Saga.TotalAmount)));

        During(AwaitingPayment,
            When(PaymentApproved)
                .TransitionTo(AwaitingInventoryReservation)
                .Publish(context => new ReserveInventoryCommand(
                    context.Saga.OrderId,
                    JsonSerializer.Deserialize<List<InventoryLine>>(context.Saga.LinesJson) ?? [])),
            When(PaymentDeclined)
                .Then(context => context.Saga.FailureReason = context.Message.Reason)
                .TransitionTo(Cancelled)
                .Publish(context => new OrderCancelledEvent
                {
                    OrderId = context.Saga.OrderId,
                    CustomerId = context.Saga.CustomerId,
                    CustomerEmail = context.Saga.CustomerEmail,
                    CustomerName = context.Saga.CustomerName,
                    Reason = context.Message.Reason
                }));

        During(AwaitingInventoryReservation,
            When(InventoryReserved)
                .TransitionTo(Completed)
                .Publish(context => new ShipOrderCommand(context.Saga.OrderId, context.Saga.CustomerId))
                .Publish(context => new OrderCompletedEvent
                {
                    OrderId = context.Saga.OrderId,
                    CustomerId = context.Saga.CustomerId,
                    CustomerEmail = context.Saga.CustomerEmail,
                    CustomerName = context.Saga.CustomerName
                })
                .Publish(context => new SendNotificationCommand(
                    context.Saga.CustomerId,
                    context.Saga.CustomerEmail,
                    "Your order has shipped",
                    $"Order {context.Saga.OrderId} is on its way.")),
            When(InventoryReservationFailed)
                // Compensation: payment already succeeded, so it must be reversed before cancelling.
                .Then(context => context.Saga.FailureReason = context.Message.Reason)
                .Publish(context => new RefundPaymentCommand(context.Saga.OrderId, context.Saga.TotalAmount))
                .TransitionTo(Cancelled)
                .Publish(context => new OrderCancelledEvent
                {
                    OrderId = context.Saga.OrderId,
                    CustomerId = context.Saga.CustomerId,
                    CustomerEmail = context.Saga.CustomerEmail,
                    CustomerName = context.Saga.CustomerName,
                    Reason = context.Message.Reason
                }));
    }
}
