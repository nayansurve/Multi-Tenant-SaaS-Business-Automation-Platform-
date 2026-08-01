using InventorySalesSystem.DTOs;
using InventorySalesSystem.Repositories;

namespace InventorySalesSystem.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IAnalyticsRepository _repo;

        public AnalyticsService(IAnalyticsRepository repo)
        {
            _repo = repo;
        }

        public async Task<DashboardResponseDto> GetDashboard(int shopId)
        {
            // Fetch all analytics data
            var summary = await _repo.GetSummary(shopId);
            var daily = await _repo.GetDaily(shopId);
            var weekly = await _repo.GetWeekly(shopId);
            var monthly = await _repo.GetMonthly(shopId);
            var quarterly = await _repo.GetQuarterly(shopId);
            var topProducts = await _repo.GetTopProducts(shopId);
            var categories = await _repo.GetCategoryPerformance(shopId);
            var lowStock = await _repo.GetLowStock(shopId);
            var profit = await _repo.GetProfit(shopId);

            // Combine everything into one response
            return new DashboardResponseDto
            {
                Summary = summary,
                Daily = daily,
                Weekly = weekly,
                Monthly = monthly,
                Quarterly = quarterly,
                TopProducts = topProducts,
                Categories = categories,
                LowStock = lowStock,
                Profit = profit
            };
        }
    }
}
