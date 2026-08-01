using InventorySalesSystem.DTOs;

namespace InventorySalesSystem.Repositories
{
    public interface IAnalyticsRepository
    {
        Task<DashboardSummaryDto> GetSummary(int shopId);
        Task<List<DailySalesDto>> GetDaily(int shopId);
        Task<List<WeeklySalesDto>> GetWeekly(int shopId);
        Task<List<MonthlySalesDto>> GetMonthly(int shopId);
        Task<List<QuarterlySalesDto>> GetQuarterly(int shopId);
        Task<List<TopProductDto>> GetTopProducts(int shopId);
        Task<List<CategoryPerformanceDto>> GetCategoryPerformance(int shopId);
        Task<List<LowStockDto>> GetLowStock(int shopId);
        Task<ProfitDto> GetProfit(int shopId);
    }
}
