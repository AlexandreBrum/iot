using IoT.Domain.Models; // Supondo que seus DTOs/Models estejam aqui

namespace IoT.Application.Interfaces;

public interface ITelemetryService
{
    /// <summary>
    /// Lista dispositivos com suporte a filtros básicos e paginação.
    /// </summary>
    [cite_start]Task<PagedResult<DeviceDto>> GetDevicesAsync(DeviceFilter filter, int page); [cite: 38]

    /// <summary>
    /// Retorna a telemetria bruta para um dispositivo e métrica em uma janela de tempo.
    /// </summary>
    Task<PagedResult<RawTelemetryDto>> GetRawDataAsync(
        Guid deviceId, 
        string metric, 
        DateTime start, 
        DateTime end, 
        [cite_start]int page); [cite: 40]

    /// <summary>
    /// Retorna os agregados atuais (últimos valores) para um dispositivo por métrica.
    /// </summary>
    [cite_start]Task<IEnumerable<CurrentAggregateDto>> GetCurrentAggregatesAsync(Guid deviceId); [cite: 41]

    /// <summary>
    /// Retorna agregados históricos agrupados por intervalos (hora/dia).
    /// </summary>
    Task<IEnumerable<HistoricalAggregateDto>> GetAggregatedHistoryAsync(
        Guid deviceId, 
        string metric, 
        string interval, 
        DateTime start, 
        [cite_start]DateTime end); [cite: 42, 58]

    /// <summary>
    /// Retorna alertas disparados em uma janela de tempo (se Outcome 1 for implementado).
    /// </summary>
    Task<PagedResult<AlertDto>> GetAlertsAsync(
        Guid deviceId, 
        DateTime start, 
        DateTime end, 
        string? severity, 
        [cite_start]int page); [cite: 43]
}