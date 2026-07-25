namespace Notification.API.Email.Templates.Models;

public abstract class BaseEmailModel
{
    // Heading shown inside the email body (not the mail subject).
    public abstract string Title { get; }

    public virtual string FooterNote => "This is an automated message from Mike.Ecommerce — please do not reply.";

    // Convention: OrderConfirmationEmailModel -> OrderConfirmationEmail.cshtml
    public string TemplateName => GetType().Name.EndsWith("Model") ? GetType().Name[..^"Model".Length] : GetType().Name;
}
