using System.Globalization;
using System.Reflection;
using BuildingBlocks.Messaging.MassTransit;
using BuildingBlocks.Observability;
using Notification.API.Email;

// Containers have no OS locale configured, so the ambient culture falls back to Invariant
// (whose currency symbol is the generic "¤") — pin en-IN so email templates render "₹" prices.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-IN");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-IN");

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("notification-api");

builder.Services.AddEmailServices(builder.Configuration);

// Consumer-only service — never publishes, so no outbox needed here.
builder.Services.AddMessageBroker(builder.Configuration, assembly: Assembly.GetExecutingAssembly());

var app = builder.Build();

app.UseObservability();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
