using BuildingBlocks.CQRS;
using Ordering.Domain.Enums;

namespace Ordering.Application.Orders.Commands.UpdateOrderStatus;

public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus Status) : ICommand<UpdateOrderStatusResult>;

public record UpdateOrderStatusResult(bool IsSuccess);
