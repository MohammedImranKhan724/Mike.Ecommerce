namespace Notification.API.Email;

public sealed class EmailMessage
{
    public IList<string> ToList { get; set; } = [];

    public string Subject { get; set; } = default!;

    public string Body { get; set; } = default!;

    public bool IsHtml { get; set; } = true;
}
