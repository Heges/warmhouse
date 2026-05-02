namespace temperature_api.Domain.Models
{
    public class Location
    {
        public string GetBySensorId(string? sensorId)
        {
            return sensorId switch
            {
                "1" => "Living Room",
                "2" => "Bedroom",
                "3" => "Kitchen",
                _ => "Unknown"
            };
        }
    }
}