namespace Notification.API.Email.Templates.Models;

public sealed class OrderConfirmationEmailModel : BaseEmailModel
{
    public override string Title => "Order confirmed";

    public string CustomerName { get; set; } = default!;

    public Guid OrderId { get; set; }

    public decimal TotalAmount { get; set; }

    public List<OrderLineItem> Lines { get; set; } = [];
}

// Ordering doesn't retain product names (Catalog owns that data), so the confirmation email
// identifies lines by ProductId — matches the same convention already used on the Orders page.
public sealed record OrderLineItem(Guid ProductId, int Quantity, decimal Price);
