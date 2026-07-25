using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace Notification.API.Email.Providers;

public sealed class SmtpEmailProvider(IOptionsMonitor<EmailServiceOptions> options, ILogger<SmtpEmailProvider> logger) : IEmailProvider
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var smtpSettings = options.CurrentValue.Smtp;

        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(smtpSettings.DefaultFromName, smtpSettings.DefaultFromEmail));

        foreach (var to in message.ToList)
        {
            if (!string.IsNullOrWhiteSpace(to))
            {
                email.To.Add(MailboxAddress.Parse(to));
            }
        }

        if (email.To.Count == 0)
        {
            logger.LogWarning("No valid recipient addresses; skipping email send.");
            return;
        }

        email.Subject = message.Subject;
        email.Body = new TextPart(message.IsHtml ? TextFormat.Html : TextFormat.Plain)
        {
            Text = message.Body
        };

        try
        {
            using var smtp = new SmtpClient();

            var secureSocket = smtpSettings.UseSSL
                ? SecureSocketOptions.SslOnConnect
                : smtpSettings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;

            logger.LogInformation("Connecting to SMTP server {Host}:{Port} using {SocketOption}", smtpSettings.Host, smtpSettings.HostPort, secureSocket);

            await smtp.ConnectAsync(smtpSettings.Host, smtpSettings.HostPort, secureSocket, cancellationToken);

            // Dev SMTP catchers (e.g. Mailpit, used in docker-compose) don't advertise AUTH at
            // all — calling AuthenticateAsync against them throws, so only authenticate when
            // credentials are actually configured.
            if (!string.IsNullOrEmpty(smtpSettings.UserName))
            {
                await smtp.AuthenticateAsync(smtpSettings.UserName, smtpSettings.Password ?? string.Empty, cancellationToken);
            }

            logger.LogInformation("Sending email to {Recipients}", string.Join(", ", email.To));

            await smtp.SendAsync(email, cancellationToken);

            await smtp.DisconnectAsync(true, cancellationToken);

            logger.LogInformation("Email sent successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while sending email.");
            throw;
        }
    }
}
