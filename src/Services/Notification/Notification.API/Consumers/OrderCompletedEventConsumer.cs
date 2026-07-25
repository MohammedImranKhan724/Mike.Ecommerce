using BuildingBlocks.Messaging.Events;
using MassTransit;
using Notification.API.Email;
using Notification.API.Email.Templates.Models;

namespace Notification.API.Consumers;

public class OrderCompletedEventConsumer(IEmailSender emailSender) : IConsumer<OrderCompletedEvent>
{
    public Task Consume(ConsumeContext<OrderCompletedEvent> context)
    {
        var message = context.Message;

        return emailSender.SendAsync(message.CustomerEmail, "Your order is complete", new OrderCompletedEmailModel
        {
            CustomerName = message.CustomerName,
            OrderId = message.OrderId
        }, context.CancellationToken);
    }
}
