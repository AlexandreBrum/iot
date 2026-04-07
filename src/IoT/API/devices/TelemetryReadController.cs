using IoT.Application.Interfaces.ITelemetryService;

[ApiController]
[Route("api/devices")]
public class TelemetryReadController : ControllerBase
{
    private readonly ITelemetryService _service;

    public TelemetryReadController(ITelemetryService service) => _service = service;

    [cite_start]// Retorna lista de dispositivos com filtros e paginação [cite: 38]
    [HttpGet]
    public async Task<IActionResult> ListDevices([FromQuery] DeviceFilter filter, [FromQuery] int page = 1) 
        => Ok(await _service.GetDevicesAsync(filter, page));

    [cite_start]// Retorna telemetria bruta em uma janela de tempo com paginação 
    [HttpGet("{deviceId}/metrics/{metric}/raw")]
    public async Task<IActionResult> GetRawTelemetry(
        Guid deviceId, 
        string metric, 
        [FromQuery] DateTime start, 
        [FromQuery] DateTime end, 
        [FromQuery] int page = 1) 
        => Ok(await _service.GetRawDataAsync(deviceId, metric, start, end, page));

    [cite_start]// Retorna agregados históricos agrupados por hora ou dia 
    [HttpGet("{deviceId}/metrics/{metric}/history")]
    public async Task<IActionResult> GetHistoricalAggregates(
        Guid deviceId, 
        string metric, 
        [FromQuery] string interval, // "hour" ou "day" [cite: 42]
        [FromQuery] DateTime start, 
        [FromQuery] DateTime end) 
        => Ok(await _service.GetAggregatedHistoryAsync(deviceId, metric, interval, start, end));
}