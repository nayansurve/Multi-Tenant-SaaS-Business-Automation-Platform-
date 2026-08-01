using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Services
{
    public interface ICategoryService
    {
        Task<string> CreateCategory(CreateCategoryDto dto, int shopId);
        Task<List<Category>> GetCategories(int shopId);
        Task<string> UpdateCategory(int id,UpdateCategoryDto dto , int  shopId);
        Task<string> DeleteCategory(int id,int shopId);
    }
}
