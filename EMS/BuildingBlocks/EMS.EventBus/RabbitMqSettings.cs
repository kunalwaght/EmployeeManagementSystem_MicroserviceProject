namespace EMS.EventBus;

public class RabbitMqSettings
{
    public const string HostHeaderName = "RabbitMQ:Host";
    public const string UsernameHeaderName = "RabbitMQ:Username";
    public const string PasswordHeaderName = "RabbitMQ:Password";

    public string Host { get; set; } = "localhost";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}
