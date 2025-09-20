using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Common.Messaging.Extensions;

public static class MessagingExtensions
{
    public static IServiceCollection AddMassTransitRabbitMq(this IServiceCollection services, IConfiguration configuration, Assembly? assembly = null)
    {
        var rabbitMqSettings = configuration.GetSection("RabbitMq") ?? throw new ArgumentException("RabbitMq settings cannot be null");
        return services.AddMassTransit(x =>
        {
            x.SetKebabCaseEndpointNameFormatter();

            if (assembly is not null) x.AddConsumers(assembly);
            x.UsingRabbitMq((context, configuration) =>
            {
                // configure the RabbitMQ host, username, and password
                configuration.Host(rabbitMqSettings["Host"], h =>
                {
                    h.Username(rabbitMqSettings["Username"]!);
                    h.Password(rabbitMqSettings["Password"]!);
                });

                // automatically configure endpoints for all consumers
                configuration.ConfigureEndpoints(context);
            });
        });
    }
}
