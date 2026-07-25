using Ordering.Domain.Abstractions;
using Ordering.Domain.Enums;
using Ordering.Domain.Events;
using Ordering.Domain.Exceptions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Models;

public class Order : Aggregate<OrderId>
{
    private readonly List<OrderItem> _orderItems = [];

    public CustomerId CustomerId { get; private set; } = default!;
    public OrderName OrderName { get; private set; } = default!;
    public Address ShippingAddress { get; private set; } = default!;
    public Address BillingAddress { get; private set; } = default!;
    public Payment Payment { get; private set; } = default!;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public string? PromoCode { get; private set; }
    public decimal DiscountAmount { get; private set; }

    public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();
    public decimal TotalPrice => _orderItems.Sum(item => item.Price * item.Quantity) - DiscountAmount;

    private Order()
    {
        // EF Core
    }

    public static Order Create(
        OrderId id,
        CustomerId customerId,
        OrderName orderName,
        Address shippingAddress,
        Address billingAddress,
        Payment payment,
        string? promoCode = null,
        decimal discountAmount = 0m)
    {
        var order = new Order
        {
            Id = id,
            CustomerId = customerId,
            OrderName = orderName,
            ShippingAddress = shippingAddress,
            BillingAddress = billingAddress,
            Payment = payment,
            Status = OrderStatus.Pending,
            PromoCode = promoCode,
            DiscountAmount = discountAmount
        };

        order.AddDomainEvent(new OrderCreatedEvent(order));

        return order;
    }

    public void UpdateDetails(OrderName orderName, Address shippingAddress, Address billingAddress, Payment payment)
    {
        OrderName = orderName;
        ShippingAddress = shippingAddress;
        BillingAddress = billingAddress;
        Payment = payment;

        AddDomainEvent(new OrderUpdatedEvent(this));
    }

    public void Add(ProductId productId, int quantity, decimal price)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Order item quantity must be greater than zero.");
        }

        _orderItems.Add(new OrderItem(Id, productId, quantity, price));
    }

    public void MarkAsPaid()
    {
        EnsureTransitionAllowed(OrderStatus.Pending, OrderStatus.Paid);
        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderUpdatedEvent(this));
    }

    public void MarkAsShipped()
    {
        EnsureTransitionAllowed(OrderStatus.Paid, OrderStatus.Shipped);
        Status = OrderStatus.Shipped;
        AddDomainEvent(new OrderUpdatedEvent(this));
    }

    public void MarkAsCompleted()
    {
        EnsureTransitionAllowed(OrderStatus.Shipped, OrderStatus.Completed);
        Status = OrderStatus.Completed;
        AddDomainEvent(new OrderUpdatedEvent(this));
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            throw new DomainException($"Cannot cancel an order in '{Status}' status.");
        }

        Status = OrderStatus.Cancelled;
        AddDomainEvent(new OrderUpdatedEvent(this));
    }

    private void EnsureTransitionAllowed(OrderStatus expectedCurrent, OrderStatus target)
    {
        if (Status != expectedCurrent)
        {
            throw new DomainException($"Cannot transition order from '{Status}' to '{target}' (expected '{expectedCurrent}').");
        }
    }
}
