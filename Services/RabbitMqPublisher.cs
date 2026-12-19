using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace ERPulseAI.WebApi.Services;

public class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private const string QueueName = "erpulse-violations";

    public RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task PublishViolationAsync(object payload)
    {
        try
        {
            var hostName = _configuration["RabbitMQ:Host"] ?? "localhost";
            var factory = new ConnectionFactory { HostName = hostName };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var json = JsonSerializer.Serialize(payload);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;

            channel.BasicPublish(
                exchange: "",
                routingKey: QueueName,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("RabbitMQ kuyruğuna mesaj gönderildi: {QueueName}", QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("RabbitMQ bağlantısı kurulamadı (konteyner kapalı olabilir): {Message}", ex.Message);
        }

        return Task.CompletedTask;
    }
}
