using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Repositories
{
    public interface ISalesRepository
    {
        Task CreateSale(int shopId, string json);
        Task<List<Sale>> GetSales(int shopId);
        Task<List<SaleDetailsDto>> GetSaleDetails(int saleId, int shopId);
        Task<List<Product>> GetLowStock(int shopId);
    }
}
