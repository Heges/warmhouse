using temperature_api.Presentation.TemperatureAPI;

namespace temperature_api.Application.Interfaces
{
    public interface ITemperatureServices
    {
        public TemperatureResponse GetTemperature(string? location, string? sensorId);
    }
}
