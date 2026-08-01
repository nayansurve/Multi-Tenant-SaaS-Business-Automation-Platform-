using InventorySalesSystem.Data;
using InventorySalesSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddProduct(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task<List<Product>> GetProductsByShop(int shopId)
        {
            return await _context.Products
                .Where(p => p.ShopId == shopId && !p.IsDeleted)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }

        public async Task Delete(Product product)
        {
            _context.Products.Update(product);
        }

        public async Task<bool> IsProductUsed(int productId)
        {
            return false;
        }

        public async Task<List<Product>> Search(string? name, int? categoryId , int shopId)
        {
            var query = _context.Products
                .Where(p => p.ShopId == shopId && !p.IsDeleted);

            if(!string.IsNullOrEmpty(name))
                query = query.Where(p => p.Name.Contains(name));

            if(categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            return await query.ToListAsync();
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
