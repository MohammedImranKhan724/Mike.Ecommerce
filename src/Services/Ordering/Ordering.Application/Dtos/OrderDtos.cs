using Ordering.Domain.Enums;

namespace Ordering.Application.Dtos;

public record AddressDto(string FirstName, string LastName, string EmailAddress, string AddressLine, string Country, string State, string ZipCode);

public record PaymentDto(string CardName, string CardNumber, string Expiration, string Cvv, int PaymentMethod);

public record OrderItemDto(Guid ProductId, int Quantity, decimal Price);

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    string OrderName,
    AddressDto ShippingAddress,
    AddressDto BillingAddress,
    PaymentDto Payment,
    OrderStatus Status,
    List<OrderItemDto> OrderItems,
    string? PromoCode = null,
    decimal DiscountAmount = 0m);
