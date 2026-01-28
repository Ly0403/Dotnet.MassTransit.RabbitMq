using Microsoft.Extensions.Options;

namespace Dotnet.MassTransit.RabbitMq.Presentation.Options;

public sealed class RabbitMqConfiguration(IConfiguration configuration) 
    : IConfigureOptions<RabbitMqOptions>
{
    public void Configure(RabbitMqOptions options)
    {
        configuration.GetSection("RabbitMq").Bind(options);        
    }
}
