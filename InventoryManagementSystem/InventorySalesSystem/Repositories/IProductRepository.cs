using InventorySalesSystem.Entities;
namespace InventorySalesSystem.Repositories
{
    public interface IProductRepository
    {
        Task AddProduct(Product product);
        Task<List<Product>> GetProductsByShop(int shopId);
        Task<Product?> GetById(int id);
        Task Delete(Product product);
        Task<bool> IsProductUsed(int productId);
        Task<List<Product>> Search(string? name, int? categoryId, int shopId);
        Task SaveChanges();
    }
}
