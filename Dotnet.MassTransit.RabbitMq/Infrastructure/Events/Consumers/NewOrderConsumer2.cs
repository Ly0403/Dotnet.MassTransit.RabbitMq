using Dotnet.MassTransit.RabbitMq.Domain.Dto;
using MassTransit;

namespace Dotnet.MassTransit.RabbitMq.Infrastructure.Events.Consumers;

public class NewOrderConsumer2 : IConsumer<CreateOrderEvent>
{
    public Task Consume(ConsumeContext<CreateOrderEvent> context)
    {
        Console.WriteLine($"The order is take by consumer 2 at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}
