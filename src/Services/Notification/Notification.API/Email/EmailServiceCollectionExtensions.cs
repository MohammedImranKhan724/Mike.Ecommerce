using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.API.Email.Providers;

namespace Notification.API.Email;

public static class EmailServiceCollectionExtensions
{
    public static IServiceCollection AddEmailServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EmailServiceOptions>()
            .Bind(configuration.GetSection(EmailServiceOptions.SectionName));

        services.AddSingleton<IEmailTemplateRenderer, RazorEmailTemplateRenderer>();
        services.AddScoped<IEmailProvider, SmtpEmailProvider>();
        services.AddScoped<IEmailSender, EmailSender>();

        return services;
    }
}
