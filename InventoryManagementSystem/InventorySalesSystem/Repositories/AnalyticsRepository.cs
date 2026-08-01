using InventorySalesSystem.Data;
using InventorySalesSystem.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly AppDbContext _context;

        public AnalyticsRepository(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<DashboardSummaryDto> GetSummary(int shopId)
        {
            return (await _context.DashboardSummary
                .FromSqlRaw("EXEC GetDashboardSummary @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync())
                .FirstOrDefault();
        }

      
        public async Task<List<DailySalesDto>> GetDaily(int shopId)
        {
            return await _context.DailySales
                .FromSqlRaw("EXEC GetDailySales @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }


        public async Task<List<WeeklySalesDto>> GetWeekly(int shopId)
        {
            return await _context.WeeklySales
                .FromSqlRaw("EXEC GetWeeklySales @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<List<MonthlySalesDto>> GetMonthly(int shopId)
        {
            return await _context.MonthlySales
                .FromSqlRaw("EXEC GetMonthlySales @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<List<QuarterlySalesDto>> GetQuarterly(int shopId)
        {
            return await _context.QuarterlySales
                .FromSqlRaw("EXEC GetQuarterlySales @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<List<TopProductDto>> GetTopProducts(int shopId)
        {
            return await _context.TopProducts
                .FromSqlRaw("EXEC GetTopProducts @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<List<CategoryPerformanceDto>> GetCategoryPerformance(int shopId)
        {
            return await _context.CategoryPerformance
                .FromSqlRaw("EXEC GetCategoryPerformance @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<List<LowStockDto>> GetLowStock(int shopId)
        {
            return await _context.LowStock
                .FromSqlRaw("EXEC GetLowStockProducts @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync();
        }

        public async Task<ProfitDto> GetProfit(int shopId)
        {
            return (await _context.Profit
                .FromSqlRaw("EXEC GetProfitAnalysis @ShopId",
                    new SqlParameter("@ShopId", shopId))
                .ToListAsync())
                .FirstOrDefault();
        }
    }
}
