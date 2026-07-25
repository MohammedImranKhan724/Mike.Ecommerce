using Notification.API.Email.Templates.Models;

namespace Notification.API.Email;

public interface IEmailSender
{
    /// <summary>Renders the Razor template matching the model type (OrderConfirmationEmailModel
    /// -> OrderConfirmationEmail.cshtml) and sends it. No-ops (with a log line) when mailing is
    /// disabled or the recipient address is missing, rather than throwing.</summary>
    Task SendAsync(string toEmail, string subject, BaseEmailModel model, CancellationToken cancellationToken = default);
}
