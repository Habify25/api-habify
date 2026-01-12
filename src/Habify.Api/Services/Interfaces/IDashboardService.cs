using Habify.Api.Dtos.Dashboards;

namespace Habify.Api.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<TodayDashboardResponseDto> GetTodayAsync();
        Task<DashboardSummaryDto> GetSummaryAsync();
    }
}