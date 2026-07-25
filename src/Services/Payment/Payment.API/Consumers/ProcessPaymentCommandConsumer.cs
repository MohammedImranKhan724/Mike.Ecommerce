using BuildingBlocks.Messaging.Commands;
using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using Payment.API.Data;
using Payment.API.Models;

namespace Payment.API.Consumers;

/// <summary>
/// Mock payment gateway — no real processor integration, so it decides approve/decline from the
/// amount alone. Amounts over ₹100,000 deterministically decline, which is also how you exercise
/// the saga's "payment declined" branch end-to-end without any special test hooks.
/// </summary>
public class ProcessPaymentCommandConsumer(PaymentDbContext dbContext, ILogger<ProcessPaymentCommandConsumer> logger)
    : IConsumer<ProcessPaymentCommand>
{
    private const decimal DeclineThreshold = 50_000_000m; // ₹5 crore — matches the Catalog product price cap

    public async Task Consume(ConsumeContext<ProcessPaymentCommand> context)
    {
        var command = context.Message;
        var approved = command.Amount > 0 && command.Amount <= DeclineThreshold;

        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            OrderId = command.OrderId,
            CustomerId = command.CustomerId,
            Amount = command.Amount,
            Status = approved ? PaymentTransactionStatus.Approved : PaymentTransactionStatus.Declined,
            DeclineReason = approved ? null : $"Amount {command.Amount:C} exceeds the mock gateway's approval threshold."
        };

        dbContext.PaymentTransactions.Add(transaction);
        await dbContext.SaveChangesAsync(context.CancellationToken);

        if (approved)
        {
            logger.LogInformation("Payment approved for order {OrderId}: {Amount:C}", command.OrderId, command.Amount);
            await context.Publish(new PaymentApprovedEvent
            {
                OrderId = command.OrderId,
                Amount = command.Amount,
                TransactionId = transaction.Id.ToString()
            });
        }
        else
        {
            logger.LogInformation("Payment declined for order {OrderId}: {Reason}", command.OrderId, transaction.DeclineReason);
            await context.Publish(new PaymentDeclinedEvent
            {
                OrderId = command.OrderId,
                Amount = command.Amount,
                Reason = transaction.DeclineReason!
            });
        }
    }
}
