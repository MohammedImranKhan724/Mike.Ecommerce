using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Enrichers.Span;

namespace BuildingBlocks.Observability;

public static class ObservabilityExtensions
{
    /// <summary>
    /// Wires Serilog (console + Seq) and OpenTelemetry (tracing to Jaeger via OTLP, metrics via
    /// the Prometheus scraping endpoint) with a consistent config shape across every service.
    /// Call right after WebApplication.CreateBuilder(args). Config keys:
    /// Serilog:Seq:Url (default http://localhost:5341), Otel:OtlpEndpoint (default http://localhost:4317).
    /// </summary>
    public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder, string serviceName)
    {
        var seqUrl = builder.Configuration["Serilog:Seq:Url"] ?? "http://localhost:5341";
        var otlpEndpoint = builder.Configuration["Otel:OtlpEndpoint"] ?? "http://localhost:4317";

        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithSpan()
                .Enrich.WithProperty("Service", serviceName)
                .WriteTo.Console()
                .WriteTo.Seq(seqUrl);
        });

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(serviceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddSource("MassTransit")
                .AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint)))
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddPrometheusExporter());

        return builder;
    }

    /// <summary>Maps the Prometheus scraping endpoint at /metrics. Call after builder.Build().</summary>
    public static WebApplication UseObservability(this WebApplication app)
    {
        app.MapPrometheusScrapingEndpoint();
        return app;
    }
}
