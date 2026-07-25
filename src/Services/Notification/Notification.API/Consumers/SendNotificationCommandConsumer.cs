using BuildingBlocks.Messaging.Commands;
using MassTransit;
using Notification.API.Email;
using Notification.API.Email.Templates.Models;

namespace Notification.API.Consumers;

/// <summary>
/// Generic notification channel for free-text messages the saga fires without a dedicated
/// template (currently: "your order has shipped"). No durable idempotency store here (an
/// explicit simplification for this demo); MassTransit's own retry policy already keeps
/// duplicate delivery rare enough that a duplicate email is harmless.
/// </summary>
public class SendNotificationCommandConsumer(IEmailSender emailSender) : IConsumer<SendNotificationCommand>
{
    public Task Consume(ConsumeContext<SendNotificationCommand> context)
    {
        var message = context.Message;

        return emailSender.SendAsync(message.CustomerEmail, message.Subject, new GenericNotificationEmailModel
        {
            Subject = message.Subject,
            Message = message.Message
        }, context.CancellationToken);
    }
}
