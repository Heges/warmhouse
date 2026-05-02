namespace temperature_api.Domain.Models
{
    public class Sensors
    {
        public string GetByLocation(string? location)
        {
            return location switch
            {
                "Living Room" => "1",
                "Bedroom" => "2",
                "Kitchen" => "3",
                _ => "0"
            };
        }
    }
}
