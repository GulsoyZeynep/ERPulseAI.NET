namespace ERPulseAI.WebApi.Services;

public interface IRabbitMqPublisher
{
    Task PublishViolationAsync(object payload);
}