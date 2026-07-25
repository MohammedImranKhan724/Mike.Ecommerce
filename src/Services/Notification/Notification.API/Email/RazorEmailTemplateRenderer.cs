using System.Dynamic;
using Notification.API.Email.Templates.Models;
using RazorLight;

namespace Notification.API.Email;

/// <summary>
/// Renders the embedded .cshtml templates in Email/Templates. Registered as a singleton — the
/// engine compiles each template once and caches it (see RazorEmailServiceExtensions).
/// </summary>
public sealed class RazorEmailTemplateRenderer : IEmailTemplateRenderer
{
    private readonly RazorLightEngine _engine = new RazorLightEngineBuilder()
        .UseEmbeddedResourcesProject(typeof(RazorEmailTemplateRenderer).Assembly, "Notification.API.Email.Templates")
        .UseMemoryCachingProvider()
        .Build();

    public Task<string> RenderAsync(BaseEmailModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        dynamic viewBag = new ExpandoObject();
        viewBag.Title = model.Title;
        viewBag.FooterNote = model.FooterNote;

        return _engine.CompileRenderAsync(model.TemplateName, model, (ExpandoObject)viewBag);
    }
}
