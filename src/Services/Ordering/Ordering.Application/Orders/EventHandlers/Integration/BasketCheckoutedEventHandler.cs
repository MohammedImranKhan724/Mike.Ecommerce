using BuildingBlocks.Messaging.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.CreateOrder;

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class BasketCheckoutedEventHandler(ISender sender, ILogger<BasketCheckoutedEventHandler> logger)
    : IConsumer<BasketCheckoutedEvent>
{
    public async Task Consume(ConsumeContext<BasketCheckoutedEvent> context)
    {
        var message = context.Message;

        logger.LogInformation("Integration event handled: {IntegrationEvent} for customer {CustomerId}",
            nameof(BasketCheckoutedEvent), message.CustomerId);

        var addressDto = new AddressDto(message.FirstName, message.LastName, message.EmailAddress, message.AddressLine, message.Country, message.State, message.ZipCode);
        var paymentDto = new PaymentDto(message.CardName, message.CardNumber, message.Expiration, message.Cvv, message.PaymentMethod);

        var orderDto = new OrderDto(
            Id: Guid.NewGuid(),
            CustomerId: message.CustomerId,
            OrderName: message.UserName,
            ShippingAddress: addressDto,
            BillingAddress: addressDto,
            Payment: paymentDto,
            Status: Ordering.Domain.Enums.OrderStatus.Pending,
            OrderItems: [.. message.Items.Select(item => new OrderItemDto(item.ProductId, item.Quantity, item.Price))],
            PromoCode: message.PromoCode,
            DiscountAmount: message.DiscountAmount);

        await sender.Send(new CreateOrderCommand(orderDto), context.CancellationToken);
    }
}
