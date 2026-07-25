using BuildingBlocks.Messaging.Events;
using MassTransit;
using Notification.API.Email;
using Notification.API.Email.Templates.Models;

namespace Notification.API.Consumers;

public class OrderCreatedEventConsumer(IEmailSender emailSender) : IConsumer<OrderCreatedEvent>
{
    public Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;

        return emailSender.SendAsync(message.CustomerEmail, "Order confirmed", new OrderConfirmationEmailModel
        {
            CustomerName = message.CustomerName,
            OrderId = message.OrderId,
            TotalAmount = message.TotalAmount,
            Lines = [.. message.Lines.Select(l => new OrderLineItem(l.ProductId, l.Quantity, l.Price))]
        }, context.CancellationToken);
    }
}
