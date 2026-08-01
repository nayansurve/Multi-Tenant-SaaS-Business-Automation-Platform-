using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Services
{
    public interface IProductService
    {
        Task<string> Create(CreateProductDto dto, int shopId);
        Task<object> GetAll(int shopId);
        Task<string> Update(UpdateProductDto dto, int shopId);
        Task<string> Delete(int id , int shopId);
        Task<string> AddStock(UpdateStockDto dto, int shopId);
        Task<string> ReduceStock(int productId, int quantity, int shopId);
        Task<List<Product>> Search(string? name, int? categoryId, int shopId);
    }
}
