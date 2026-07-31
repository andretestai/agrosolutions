using AlertService.DTOs;
using MassTransit;

namespace AlertService.Services
{
    public class SensorDataEventConsumer : IConsumer<SensorDataEvent>
    {
        private readonly AlertService _alertService;

        public SensorDataEventConsumer(AlertService alertService)
        {
            _alertService = alertService;
        }
        public Task Consume(ConsumeContext<SensorDataEvent> context)
        {
            _alertService.ProcessSensorData(context.Message);
            return Task.CompletedTask;
        }
    }
}
