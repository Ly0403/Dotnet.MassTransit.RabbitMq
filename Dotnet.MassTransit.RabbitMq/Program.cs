using Dotnet.MassTransit.RabbitMq.Domain.Dto;
using Dotnet.MassTransit.RabbitMq.Infrastructure.Events.Consumers;
using Dotnet.MassTransit.RabbitMq.Presentation.Options;
using MassTransit;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddOptions<RabbitMqOptions>()
    .ValidateOnStart()
    .ValidateDataAnnotations();

builder.Services
    .ConfigureOptions<RabbitMqConfiguration>()
    .AddMassTransit(cfg =>
    {
        cfg.AddConsumer<NewOrderConsumer>();
        cfg.AddConsumer<NewOrderConsumer2>();
        cfg.SetKebabCaseEndpointNameFormatter();
        cfg.UsingRabbitMq((context, config) =>
        {
            var settings = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
            config.Host(new Uri(settings.Host), h =>
            {
                h.Username(settings.Username);
                h.Password(settings.Password);
            });

            config.ReceiveEndpoint("test-queue", e =>
            {
                e.ConfigureConsumer<NewOrderConsumer>(context);
                e.ConfigureConsumer<NewOrderConsumer>(context);
            });

            config.ConfigureEndpoints(context);
        });
    });

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/publish", (IPublishEndpoint publisher) =>
{
    publisher.Publish(new CreateOrderEvent(Guid.NewGuid()));

    return Results.NoContent();
});

app.MapGet("/publish/{queue}", async (string queue, ISendEndpointProvider provider) =>
{
    ISendEndpoint endpoint = await provider.GetSendEndpoint(new Uri($"queue:{queue}"));

    await endpoint.Send(new CreateOrderEvent(Guid.NewGuid()));

    return Results.NoContent();
});

app.Run();