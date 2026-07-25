namespace Notification.API.Email.Templates.Models;

/// <summary>Backs SendNotificationCommand — a free-text notification the saga can fire without a
/// dedicated template (currently used for the "your order has shipped" message).</summary>
public sealed class GenericNotificationEmailModel : BaseEmailModel
{
    public required string Subject { get; set; }

    public override string Title => Subject;

    public string Message { get; set; } = default!;
}
