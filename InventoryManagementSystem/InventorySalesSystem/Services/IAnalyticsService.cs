using InventorySalesSystem.DTOs;

namespace InventorySalesSystem.Services
{
    public interface IAnalyticsService
    {
        Task<DashboardResponseDto> GetDashboard(int shopId);
    }
}
