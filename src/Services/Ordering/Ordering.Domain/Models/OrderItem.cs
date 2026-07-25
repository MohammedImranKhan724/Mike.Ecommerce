using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Models;

public class OrderItem
{
    public OrderItemId Id { get; private set; } = default!;
    public OrderId OrderId { get; private set; } = default!;
    public ProductId ProductId { get; private set; } = default!;
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }

    private OrderItem()
    {
        // EF Core
    }

    public OrderItem(OrderId orderId, ProductId productId, int quantity, decimal price)
    {
        Id = OrderItemId.Of(Guid.NewGuid());
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
    }
}
