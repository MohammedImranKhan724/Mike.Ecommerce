using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordering.Application.Data;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class InventoryReservedEventConsumer(IApplicationDbContext dbContext, ILogger<InventoryReservedEventConsumer> logger)
    : IConsumer<InventoryReservedEvent>
{
    public async Task Consume(ConsumeContext<InventoryReservedEvent> context)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == OrderId.Of(context.Message.OrderId), context.CancellationToken);
        if (order is null)
        {
            logger.LogWarning("InventoryReservedEvent for unknown order {OrderId}", context.Message.OrderId);
            return;
        }

        // No standalone Shipping.API in this solution (per scope) — inventory reservation
        // succeeding is treated as shipment + completion happening immediately.
        order.MarkAsShipped();
        order.MarkAsCompleted();

        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
