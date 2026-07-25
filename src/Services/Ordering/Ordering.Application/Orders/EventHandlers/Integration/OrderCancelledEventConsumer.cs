using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordering.Application.Data;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Orders.EventHandlers.Integration;

/// <summary>
/// Both saga failure branches (payment declined, inventory reservation failed) publish
/// OrderCancelledEvent as their final act — this single consumer is what actually marks the
/// local Order aggregate cancelled, regardless of which branch triggered it.
/// </summary>
public class OrderCancelledEventConsumer(IApplicationDbContext dbContext, ILogger<OrderCancelledEventConsumer> logger)
    : IConsumer<OrderCancelledEvent>
{
    public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == OrderId.Of(context.Message.OrderId), context.CancellationToken);
        if (order is null)
        {
            logger.LogWarning("OrderCancelledEvent for unknown order {OrderId}", context.Message.OrderId);
            return;
        }

        order.Cancel();
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
