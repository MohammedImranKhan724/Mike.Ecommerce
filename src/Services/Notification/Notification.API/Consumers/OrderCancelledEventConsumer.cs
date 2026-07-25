using BuildingBlocks.Messaging.Events;
using MassTransit;
using Notification.API.Email;
using Notification.API.Email.Templates.Models;

namespace Notification.API.Consumers;

public class OrderCancelledEventConsumer(IEmailSender emailSender) : IConsumer<OrderCancelledEvent>
{
    public Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var message = context.Message;

        return emailSender.SendAsync(message.CustomerEmail, "Your order was cancelled", new OrderCancelledEmailModel
        {
            CustomerName = message.CustomerName,
            OrderId = message.OrderId,
            Reason = message.Reason
        }, context.CancellationToken);
    }
}
