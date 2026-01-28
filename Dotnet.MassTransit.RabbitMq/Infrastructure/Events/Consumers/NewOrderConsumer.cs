using Dotnet.MassTransit.RabbitMq.Domain.Dto;
using MassTransit;

namespace Dotnet.MassTransit.RabbitMq.Infrastructure.Events.Consumers;

public sealed class NewOrderConsumer : IConsumer<CreateOrderEvent>
{
    public Task Consume(ConsumeContext<CreateOrderEvent> context)
    {
        Console.WriteLine($"The order is take by consumer 1 at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}
