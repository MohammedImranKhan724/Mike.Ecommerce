using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Microsoft.EntityFrameworkCore;
using Ordering.Application.Data;
using Ordering.Domain.Enums;
using Ordering.Domain.Exceptions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler(IApplicationDbContext dbContext)
    : ICommandHandler<UpdateOrderStatusCommand, UpdateOrderStatusResult>
{
    public async Task<UpdateOrderStatusResult> Handle(UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == OrderId.Of(command.OrderId), cancellationToken)
            ?? throw new NotFoundException("Order", command.OrderId);

        try
        {
            switch (command.Status)
            {
                case OrderStatus.Paid:
                    order.MarkAsPaid();
                    break;
                case OrderStatus.Shipped:
                    order.MarkAsShipped();
                    break;
                case OrderStatus.Completed:
                    order.MarkAsCompleted();
                    break;
                case OrderStatus.Cancelled:
                    order.Cancel();
                    break;
                default:
                    throw new BadRequestException($"'{command.Status}' is not a valid manual status transition.");
            }
        }
        catch (DomainException ex)
        {
            // The domain layer's transition guards throw a plain DomainException (500 by default
            // in CustomExceptionHandler) — translate to BadRequestException so an illegal manual
            // transition from the admin UI surfaces as a 400 with a friendly message, not a 500.
            throw new BadRequestException(ex.Message);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateOrderStatusResult(true);
    }
}
