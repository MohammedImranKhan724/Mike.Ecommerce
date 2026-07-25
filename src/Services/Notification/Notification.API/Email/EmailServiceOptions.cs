namespace Notification.API.Email;

public class EmailServiceOptions
{
    public const string SectionName = "Email";

    /// <summary>Off by default so a lone `dotnet run` of this service (no SMTP server nearby)
    /// doesn't fail trying to send — docker-compose turns this on and points Smtp at Mailpit.</summary>
    public bool EnableMailing { get; set; }

    public SmtpOptions Smtp { get; set; } = new();
}

public class SmtpOptions
{
    public string Host { get; set; } = default!;

    public int HostPort { get; set; } = 587;

    /// <summary>Left empty for dev SMTP catchers like Mailpit, which don't require auth —
    /// SmtpEmailProvider skips AUTH entirely when this is empty.</summary>
    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string DefaultFromName { get; set; } = "Mike.Ecommerce";

    public string DefaultFromEmail { get; set; } = "orders@mike-ecommerce.local";

    public bool UseSSL { get; set; }

    public bool UseStartTls { get; set; } = true;
}
