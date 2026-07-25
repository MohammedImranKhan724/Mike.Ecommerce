using Ordering.Application.Dtos;
using Ordering.Domain.Models;

namespace Ordering.Application.Extensions;

public static class OrderExtensions
{
    public static OrderDto ToOrderDto(this Order order) => new(
        order.Id.Value,
        order.CustomerId.Value,
        order.OrderName.Value,
        new AddressDto(order.ShippingAddress.FirstName, order.ShippingAddress.LastName, order.ShippingAddress.EmailAddress, order.ShippingAddress.AddressLine, order.ShippingAddress.Country, order.ShippingAddress.State, order.ShippingAddress.ZipCode),
        new AddressDto(order.BillingAddress.FirstName, order.BillingAddress.LastName, order.BillingAddress.EmailAddress, order.BillingAddress.AddressLine, order.BillingAddress.Country, order.BillingAddress.State, order.BillingAddress.ZipCode),
        new PaymentDto(order.Payment.CardName, order.Payment.CardNumber, order.Payment.Expiration, order.Payment.Cvv, order.Payment.PaymentMethod),
        order.Status,
        [.. order.OrderItems.Select(item => new OrderItemDto(item.ProductId.Value, item.Quantity, item.Price))],
        order.PromoCode,
        order.DiscountAmount);

    public static List<OrderDto> ToOrderDtoList(this IEnumerable<Order> orders) => [.. orders.Select(ToOrderDto)];
}
