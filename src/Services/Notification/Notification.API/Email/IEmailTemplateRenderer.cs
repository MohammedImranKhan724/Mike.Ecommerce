using Notification.API.Email.Templates.Models;

namespace Notification.API.Email;

public interface IEmailTemplateRenderer
{
    Task<string> RenderAsync(BaseEmailModel model);
}
