using BuildingBlocks.Messaging.Commands;
using BuildingBlocks.Messaging.Events;
using Inventory.API.Data;
using Inventory.API.Models;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Inventory.API.Consumers;

/// <summary>
/// All-or-nothing reservation: if any line lacks enough available stock, nothing is reserved and
/// InventoryReservationFailedEvent fires — which is what triggers the saga's compensating refund.
/// </summary>
public class ReserveInventoryCommandConsumer(InventoryDbContext dbContext, ILogger<ReserveInventoryCommandConsumer> logger)
    : IConsumer<ReserveInventoryCommand>
{
    public async Task Consume(ConsumeContext<ReserveInventoryCommand> context)
    {
        var command = context.Message;
        var productIds = command.Lines.Select(l => l.ProductId).ToList();

        var stocks = await dbContext.ProductStocks
            .Where(s => productIds.Contains(s.ProductId))
            .ToDictionaryAsync(s => s.ProductId, context.CancellationToken);

        var shortages = command.Lines
            .Where(line => !stocks.TryGetValue(line.ProductId, out var stock) || stock.QuantityAvailable < line.Quantity)
            .ToList();

        if (shortages.Count != 0)
        {
            var reason = $"Insufficient stock for product(s): {string.Join(", ", shortages.Select(s => s.ProductId))}.";
            logger.LogWarning("Inventory reservation failed for order {OrderId}: {Reason}", command.OrderId, reason);

            await context.Publish(new InventoryReservationFailedEvent
            {
                OrderId = command.OrderId,
                Reason = reason
            });

            return;
        }

        foreach (var line in command.Lines)
        {
            stocks[line.ProductId].QuantityReserved += line.Quantity;

            dbContext.StockReservations.Add(new StockReservation
            {
                Id = Guid.NewGuid(),
                OrderId = command.OrderId,
                ProductId = line.ProductId,
                Quantity = line.Quantity
            });
        }

        await dbContext.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Inventory reserved for order {OrderId}", command.OrderId);

        await context.Publish(new InventoryReservedEvent
        {
            OrderId = command.OrderId,
            ReservedProductIds = productIds
        });
    }
}
