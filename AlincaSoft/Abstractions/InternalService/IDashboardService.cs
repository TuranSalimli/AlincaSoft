namespace AlincaSoftApi.Abstractions;

public interface IDashboardService
{
    Task<Response<DashboardContentStatsDTO>> GetContentStatsAsync(CancellationToken cancellationToken = default);
    Task<Response<DashboardMessageStatsDTO>> GetMessageStatsAsync(CancellationToken cancellationToken = default);
    Task<Response<List<MessageGetDTO>>> GetLatestMessagesAsync(CancellationToken cancellationToken = default);
}
