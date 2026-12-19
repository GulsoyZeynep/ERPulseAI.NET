using System.Text;
using System.Text.Json;
using ERPulseAI.WebApi.Hubs;
using Microsoft.AspNetCore.SignalR;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ERPulseAI.WebApi.BackgroundServices;

public class ViolationConsumerWorker : BackgroundService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ViolationConsumerWorker> _logger;
    private const string QueueName = "erpulse-violations";

    public ViolationConsumerWorker(
        IHubContext<NotificationHub> hubContext,
        IConfiguration configuration,
        ILogger<ViolationConsumerWorker> logger)
    {
        _hubContext = hubContext;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var hostName = _configuration["RabbitMQ:Host"] ?? "localhost";
                var factory = new ConnectionFactory
                {
                    HostName = hostName,
                    DispatchConsumersAsync = true
                };

                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare(
                    queue: QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.Received += async (_, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var messageJson = Encoding.UTF8.GetString(body);
                    var data = JsonSerializer.Deserialize<JsonElement>(messageJson);

                    _logger.LogInformation("RabbitMQ'dan ihlal olayı yakalandı, SignalR ile yayınlanıyor...");

                    await _hubContext.Clients.All.SendAsync("ReceiveViolationAlert", data, stoppingToken);
                    channel.BasicAck(ea.DeliveryTag, multiple: false);
                };

                channel.BasicConsume(queue: QueueName, autoAck: false, consumer: consumer);

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("RabbitMQ dinleyici yeniden bağlanmayı bekliyor (5 sn): {Message}", ex.Message);
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}