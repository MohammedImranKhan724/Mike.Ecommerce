namespace Shopping.Web.Models;

public record AddressModel(string FirstName, string LastName, string EmailAddress, string AddressLine, string Country, string State, string ZipCode);

public record PaymentModel(string CardName, string CardNumber, string Expiration, string Cvv, int PaymentMethod);

public record OrderItemModel(Guid ProductId, int Quantity, decimal Price);

public class OrderModel
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string OrderName { get; set; } = default!;
    public AddressModel ShippingAddress { get; set; } = default!;
    public AddressModel BillingAddress { get; set; } = default!;
    public PaymentModel Payment { get; set; } = default!;
    public string Status { get; set; } = default!;
    public List<OrderItemModel> OrderItems { get; set; } = [];
    public string? PromoCode { get; set; }
    public decimal DiscountAmount { get; set; }

    public decimal Subtotal => OrderItems.Sum(i => i.Price * i.Quantity);
    public decimal TotalPrice => Subtotal - DiscountAmount;
}
