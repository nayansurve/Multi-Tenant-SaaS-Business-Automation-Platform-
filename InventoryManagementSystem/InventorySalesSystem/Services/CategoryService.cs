using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Repositories;

namespace InventorySalesSystem.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> CreateCategory(CreateCategoryDto dto , int shopId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return "Category name is required";

            var exists = await _repo.CategoryExist(dto.Name, shopId);

            if (exists)
                return "Category already exists";

            var category = new Category
            {
                Name = dto.Name,
                ShopId = shopId,
            };

            await _repo.AddCategory(category);
            await _repo.SaveChanges();

            return "Category created successfully";
        }

        public async Task<List<Category>> GetCategories(int shopId)
        {
            return await _repo.GetCategoriesByShop(shopId);
        }

        public async Task<string> UpdateCategory(int id , UpdateCategoryDto dto , int shopId)
        {
            var category = await _repo.GetById(id);

            if (category == null || category.ShopId != shopId)
                return "Category not found";

            category.Name = dto.Name;

            await _repo.SaveChanges();

            return "Category Updated successfully..";
        }
        public async Task<string> DeleteCategory(int id , int shopId)
        {
            var category = await _repo.GetById(id);

            if (category == null || category.ShopId != shopId)
                return "Category not found";

            var isUsed = await _repo.IsCategoryUsed(id);

            if (isUsed)
                return "Cannot delete category. It have products under this category";

            await _repo.Delete(category);
            await _repo.SaveChanges();

            return "Category deleted";
        }
    }
}
