using System.ComponentModel.DataAnnotations;

namespace Dotnet.MassTransit.RabbitMq.Presentation.Options;

public sealed class RabbitMqOptions
{
    [Required]
    public string Host { get; init; } = string.Empty;

    [Required]
    public string Username { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
