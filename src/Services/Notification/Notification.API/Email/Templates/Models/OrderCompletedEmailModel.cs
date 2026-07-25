namespace Notification.API.Email.Templates.Models;

public sealed class OrderCompletedEmailModel : BaseEmailModel
{
    public override string Title => "Your order is complete";

    public string CustomerName { get; set; } = default!;

    public Guid OrderId { get; set; }
}
