using temperature_api.Application.Interfaces;
using temperature_api.Domain.Models;
using temperature_api.Presentation.TemperatureAPI;

namespace temperature_api.Application.Services
{
    public class TemperatureServices : ITemperatureServices
    {
        private readonly ILogger<TemperatureServices> _logger;
        private readonly Location _location;
        private readonly Sensors _sensors;

        public TemperatureServices(ILogger<TemperatureServices> logger, Location location, Sensors sensors)
        {
            _logger = logger;
            _location = location;
            _sensors = sensors;
        }

        public TemperatureResponse GetTemperature(string? location, string? sensorId)
        {
            var normalizedLocation = string.IsNullOrWhiteSpace(location)
                ? _location.GetBySensorId(sensorId)
                : location;

            var normalizedSensorId = string.IsNullOrWhiteSpace(sensorId)
                ? _sensors.GetByLocation(normalizedLocation)
                : sensorId;

            var temperatureValue = Math.Round(Random.Shared.NextDouble() * 15 + 15, 1);

            _logger.LogInformation("Generated temperature {TemperatureValue} for location {Location} and sensor {SensorId}", 
                temperatureValue,
                normalizedLocation,
                normalizedSensorId);

            return new TemperatureResponse
            {
                Location = normalizedLocation,
                SensorId = normalizedSensorId,
                Value = temperatureValue,
                Unit = "C",
                Status = "online",
                SensorType = "temperature",
                Timestamp = DateTimeOffset.UtcNow,
                Description = $"Temperature sensor {normalizedSensorId} in {normalizedLocation}"
            };
        }
    }
}
