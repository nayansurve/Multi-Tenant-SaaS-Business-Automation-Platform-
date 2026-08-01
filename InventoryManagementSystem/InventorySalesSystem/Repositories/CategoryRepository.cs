using InventorySalesSystem.Data;
using InventorySalesSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddCategory(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public async Task<List<Category>> GetCategoriesByShop(int shopId)
        {
            return await _context.Categories
                .Where(c => c.ShopId == shopId)
                .ToListAsync();
        }

        public async Task<Category?> GetById(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<bool> CategoryExist(string name , int shopId)
        {
            return await _context.Categories
                .AnyAsync(c => c.Name == name && c.ShopId == shopId);
        }

        public async Task<bool> IsCategoryUsed(int categoryId)
        {
            return await _context.Products
                .AnyAsync(p => p.CategoryId == categoryId);
        }

        public async Task Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
