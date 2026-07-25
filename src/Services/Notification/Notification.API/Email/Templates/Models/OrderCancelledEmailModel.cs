namespace Notification.API.Email.Templates.Models;

public sealed class OrderCancelledEmailModel : BaseEmailModel
{
    public override string Title => "Your order was cancelled";

    public string CustomerName { get; set; } = default!;

    public Guid OrderId { get; set; }

    public string Reason { get; set; } = default!;
}
