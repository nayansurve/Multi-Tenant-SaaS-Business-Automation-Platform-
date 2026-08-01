using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Repositories
{
    public interface ICategoryRepository
    {
        Task AddCategory(Category category);
        Task<List<Category>> GetCategoriesByShop(int ShopId);
        Task<Category?> GetById(int id);
        Task<bool> CategoryExist(string name, int shopId);
        Task<bool> IsCategoryUsed(int categoryId);
        Task Delete(Category category);
        Task SaveChanges();
    }
}
