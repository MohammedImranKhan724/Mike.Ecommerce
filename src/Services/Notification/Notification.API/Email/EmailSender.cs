using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notification.API.Email.Templates.Models;

namespace Notification.API.Email;

public sealed class EmailSender(
    IEmailTemplateRenderer renderer,
    IEmailProvider provider,
    IOptionsMonitor<EmailServiceOptions> options,
    ILogger<EmailSender> logger) : IEmailSender
{
    public async Task SendAsync(string toEmail, string subject, BaseEmailModel model, CancellationToken cancellationToken = default)
    {
        if (!options.CurrentValue.EnableMailing)
        {
            logger.LogInformation("Email sending is disabled — would have sent \"{Subject}\" to {ToEmail}.", subject, toEmail);
            return;
        }

        if (string.IsNullOrWhiteSpace(toEmail))
        {
            logger.LogWarning("SendAsync called with no recipient email for \"{Subject}\"; skipping.", subject);
            return;
        }

        var body = await renderer.RenderAsync(model);

        await provider.SendAsync(new EmailMessage
        {
            ToList = [toEmail],
            Subject = subject,
            Body = body,
            IsHtml = true
        }, cancellationToken);

        logger.LogInformation("Email \"{Subject}\" sent to {ToEmail}.", subject, toEmail);
    }
}
