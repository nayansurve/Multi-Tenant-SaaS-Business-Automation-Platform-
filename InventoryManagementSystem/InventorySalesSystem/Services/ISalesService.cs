using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Services
{
    public interface ISalesService
    {
        Task<string> CreateSale(CreateSaleDto dto, int shopId);
        Task<List<Sale>>  GetSales(int shopId);
        Task<List<SaleDetailsDto>> GetSaleDetails(int saleId , int shopId);
        Task<List<Product>> GetLowStock(int shopId);
    }
}
