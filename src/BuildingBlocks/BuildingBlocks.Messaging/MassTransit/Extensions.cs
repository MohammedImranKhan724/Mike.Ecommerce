using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging.MassTransit;

public static class Extensions
{
    /// <summary>
    /// Wires MassTransit over RabbitMQ. Pass <paramref name="assembly"/> so consumers in that
    /// assembly get auto-registered; omit it for publish-only services (e.g. Basket, Catalog).
    /// Sagas are deliberately NOT auto-discovered here — register them explicitly via
    /// <paramref name="configureBus"/> with <c>AddSagaStateMachine&lt;,&gt;().EntityFrameworkRepository(...)</c>,
    /// since each saga needs its own repository/database configured, which auto-discovery can't know.
    /// </summary>
    public static IServiceCollection AddMessageBroker(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly? assembly = null,
        Action<IBusRegistrationConfigurator>? configureBus = null)
    {
        services.AddMassTransit(config =>
        {
            config.SetKebabCaseEndpointNameFormatter();

            if (assembly is not null)
            {
                config.AddConsumers(assembly);
            }

            configureBus?.Invoke(config);

            config.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(new Uri(configuration["MessageBroker:Host"]!), h =>
                {
                    h.Username(configuration["MessageBroker:UserName"] ?? "guest");
                    h.Password(configuration["MessageBroker:Password"] ?? "guest");
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
