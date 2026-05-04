using System.Text.Json.Serialization;

namespace temperature_api.Presentation.TemperatureAPI
{
    public class TemperatureResponse
    {
        [JsonPropertyName("value")]
        public double Value { get; set; }

        [JsonPropertyName("unit")]
        public string Unit { get; set; } = "C";

        [JsonPropertyName("timestamp")]
        public DateTimeOffset Timestamp { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = "online";

        [JsonPropertyName("sensor_id")]
        public string SensorId { get; set; } = string.Empty;

        [JsonPropertyName("sensor_type")]
        public string SensorType { get; set; } = "temperature";

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }
}
