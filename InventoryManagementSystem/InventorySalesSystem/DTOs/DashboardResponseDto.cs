namespace InventorySalesSystem.DTOs
{
    public class DashboardResponseDto
    {
        public DashboardSummaryDto Summary { get; set; }

        public List<DailySalesDto> Daily { get; set; }

        public List<WeeklySalesDto> Weekly { get; set; }

        public List<MonthlySalesDto> Monthly { get; set; }

        public List<QuarterlySalesDto> Quarterly { get; set; }

        public List<TopProductDto> TopProducts { get; set; }

        public List<CategoryPerformanceDto> Categories { get; set; }

        public List<LowStockDto> LowStock { get; set; }

        public ProfitDto Profit { get; set; }
    }
}
