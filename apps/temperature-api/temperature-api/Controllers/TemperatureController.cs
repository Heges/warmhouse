using Microsoft.AspNetCore.Mvc;
using temperature_api.Application.Interfaces;

namespace temperature_api.Controllers
{
    [ApiController]
    [Route("temperature")]
    public class TemperatureController : ControllerBase
    {
        private readonly ITemperatureServices _services;
        private readonly ILogger<TemperatureController> _logger;

        public TemperatureController(ITemperatureServices services, ILogger<TemperatureController> logger)
        {
            _services = services;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] string? location, [FromQuery] string? sensorId)
        {
            return Ok(_services.GetTemperature(location, sensorId));
        }

        [HttpGet("{sensorId}")]
        public IActionResult GetBySensorId(string sensorId)
        {
            return Ok(_services.GetTemperature(null, sensorId));
        }
    }
}
