using IoT.Application.Interfaces;
using IoT.Domain.Models;
using IoT.Domain.Interfaces; // Onde estarão seus Repositories

namespace IoT.Application.Services;

public class TelemetryService : ITelemetryService
{
    private readonly ISqlRepository _sqlRepository; // Para Agregados e Alertas
    private readonly ICassandraRepository _cassandraRepository; // Para dados brutos

    public TelemetryService(ISqlRepository sqlRepository, ICassandraRepository cassandraRepository)
    {
        _sqlRepository = sqlRepository;
        _cassandraRepository = cassandraRepository;
    }

    [cite_start]// Retorna dispositivos com paginação [cite: 38]
    public async Task<PagedResult<DeviceDto>> GetDevicesAsync(DeviceFilter filter, int page)
    {
        return await _sqlRepository.GetDevicesAsync(filter, page);
    }

    [cite_start]// Busca telemetria bruta no Cassandra (Raw Store) [cite: 26, 40]
    public async Task<PagedResult<RawTelemetryDto>> GetRawDataAsync(
        Guid deviceId, string metric, DateTime start, DateTime end, int page)
    {
        return await _cassandraRepository.GetRawTelemetryAsync(deviceId, metric, start, end, page);
    }

    [cite_start]// Retorna agregados atuais (Read Model) [cite: 27, 41]
    public async Task<IEnumerable<CurrentAggregateDto>> GetCurrentAggregatesAsync(Guid deviceId)
    {
        return await _sqlRepository.GetCurrentValuesAsync(deviceId);
    }

    [cite_start]// Retorna histórico agrupado por hora/dia 
    public async Task<IEnumerable<HistoricalAggregateDto>> GetAggregatedHistoryAsync(
        Guid deviceId, string metric, string interval, DateTime start, DateTime end)
    {
        [cite_start]// Aqui você implementa a lógica de buscar os "buckets" ordenados [cite: 58]
        return await _sqlRepository.GetHistoricalBucketsAsync(deviceId, metric, interval, start, end);
    }

    [cite_start]// Retorna alertas (Resultado 1), filtráveis por severidade [cite: 18, 43]
    public async Task<PagedResult<AlertDto>> GetAlertsAsync(
        Guid deviceId, DateTime start, DateTime end, string? severity, int page)
    {
        return await _sqlRepository.GetAlertsAsync(deviceId, start, end, severity, page);
    }
}