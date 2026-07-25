using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using DomainEvents = Ordering.Domain.Events;
using IntegrationEvents = BuildingBlocks.Messaging.Events;

namespace Ordering.Application.Orders.EventHandlers.Domain;

public class OrderCreatedEventHandler(IPublishEndpoint publishEndpoint, ILogger<OrderCreatedEventHandler> logger)
    : INotificationHandler<DomainEvents.OrderCreatedEvent>
{
    public async Task Handle(DomainEvents.OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Domain event handled: {DomainEvent} for order {OrderId}", nameof(DomainEvents.OrderCreatedEvent), notification.Order.Id.Value);

        // Published through IPublishEndpoint here (inside the same SaveChanges pipeline the EF
        // outbox interceptor runs in), so the outbox row commits atomically with the order insert.
        var shippingAddress = notification.Order.ShippingAddress;

        await publishEndpoint.Publish(new IntegrationEvents.OrderCreatedEvent
        {
            OrderId = notification.Order.Id.Value,
            CustomerId = notification.Order.CustomerId.Value,
            CustomerEmail = shippingAddress.EmailAddress,
            CustomerName = $"{shippingAddress.FirstName} {shippingAddress.LastName}",
            TotalAmount = notification.Order.TotalPrice,
            Lines = [.. notification.Order.OrderItems.Select(item =>
                new IntegrationEvents.OrderLine(item.ProductId.Value, item.Quantity, item.Price))]
        }, cancellationToken);
    }
}
