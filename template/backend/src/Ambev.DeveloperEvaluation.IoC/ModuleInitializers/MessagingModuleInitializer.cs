using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.IoC.Messaging;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.IoC.ModuleInitializers;

public class MessagingModuleInitializer : IModuleInitializer
{
    public void Initialize(WebApplicationBuilder builder)
    {
        var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");
        var host = rabbitMqConfig["Host"];
        var port = rabbitMqConfig.GetValue<ushort>("Port");
        var username = rabbitMqConfig["Username"];
        var password = rabbitMqConfig["Password"];

        builder.Services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, port, "/", h =>
                {
                    h.Username(username!);
                    h.Password(password!);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        var publishTimeoutSeconds = rabbitMqConfig.GetValue<int>("PublishTimeoutSeconds", 10);
        var publishTimeout = TimeSpan.FromSeconds(publishTimeoutSeconds);

        builder.Services.AddScoped<MassTransitEventPublisher>();
        builder.Services.AddScoped<IEventPublisher>(sp =>
            new ResilientEventPublisher(
                sp.GetRequiredService<MassTransitEventPublisher>(),
                sp.GetRequiredService<ILogger<ResilientEventPublisher>>(),
                publishTimeout));
    }
}
