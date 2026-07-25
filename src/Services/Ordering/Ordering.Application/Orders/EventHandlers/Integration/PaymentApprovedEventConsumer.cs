using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordering.Application.Data;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class PaymentApprovedEventConsumer(IApplicationDbContext dbContext, ILogger<PaymentApprovedEventConsumer> logger)
    : IConsumer<PaymentApprovedEvent>
{
    public async Task Consume(ConsumeContext<PaymentApprovedEvent> context)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == OrderId.Of(context.Message.OrderId), context.CancellationToken);
        if (order is null)
        {
            logger.LogWarning("PaymentApprovedEvent for unknown order {OrderId}", context.Message.OrderId);
            return;
        }

        order.MarkAsPaid();
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
