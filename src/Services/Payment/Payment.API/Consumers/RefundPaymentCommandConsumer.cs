using BuildingBlocks.Messaging.Commands;
using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.API.Data;
using Payment.API.Models;

namespace Payment.API.Consumers;

/// <summary>The saga's compensating action when inventory reservation fails after payment succeeded.</summary>
public class RefundPaymentCommandConsumer(PaymentDbContext dbContext, ILogger<RefundPaymentCommandConsumer> logger)
    : IConsumer<RefundPaymentCommand>
{
    public async Task Consume(ConsumeContext<RefundPaymentCommand> context)
    {
        var original = await dbContext.PaymentTransactions
            .Where(t => t.OrderId == context.Message.OrderId && t.Status == PaymentTransactionStatus.Approved)
            .OrderByDescending(t => t.CreatedAtUtc)
            .FirstOrDefaultAsync(context.CancellationToken);

        var refund = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            OrderId = context.Message.OrderId,
            CustomerId = original?.CustomerId ?? Guid.Empty,
            Amount = context.Message.Amount,
            Status = PaymentTransactionStatus.Refunded
        };

        dbContext.PaymentTransactions.Add(refund);
        await dbContext.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Refunded {Amount:C} for order {OrderId}", context.Message.Amount, context.Message.OrderId);

        await context.Publish(new PaymentRefundedEvent
        {
            OrderId = context.Message.OrderId,
            Amount = context.Message.Amount
        });
    }
}
