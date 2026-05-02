namespace temperature_api.Domain.Models
{
    public class Temperature
    {
        public double Value { get; set; }
        public string Unit { get; set; } = "C";
    }
}
