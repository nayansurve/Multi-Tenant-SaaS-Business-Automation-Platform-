using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InventorySalesSystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductService(IProductRepository repo, ICategoryRepository categoryRepo)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
        }

        public async Task<string> Create(CreateProductDto dto , int shopId)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return "Name required";

            if (dto.StockQuantity < 0)
                return "Invalid stock";

            var category = await _categoryRepo.GetById(dto.CategoryId);

            if (category == null || category.ShopId != shopId)
                return "Invalid category";

            var product = new Product
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                CostPrice = dto.CostPrice,
                SellingPrice = dto.SellingPrice,
                StockQuantity = dto.StockQuantity,
                ShopId = shopId
            };

            await _repo.AddProduct(product);
            await _repo.SaveChanges();

            return "Product created";
        }

        public async Task<object> GetAll(int shopId)
        {
            var data = await _repo.GetProductsByShop(shopId);
            var result = data.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                costPrice = p.CostPrice,
                sellingPrice = p.SellingPrice,
                stock = p.StockQuantity,
                categoryId = p.CategoryId,
                categoryName = p.Category != null ? p.Category.Name : null
            });

            return new
            {
                count = result.Count(),
                data = result
            };
        }

        public async Task<string> Update(UpdateProductDto dto ,int shopId)
        {
            var product = await _repo.GetById(dto.Id);

            if (product == null)
                return "Not found";

            if (product.ShopId != shopId)
                return "Unauthorized";

            product.Name = dto.Name;
            product.CategoryId = dto.CategoryId;
            product.CostPrice = dto.CostPrice;
            product.SellingPrice = dto.SellingPrice;

            await _repo.SaveChanges();

            return "Updated";
        }

        public async Task<string> Delete(int id , int shopId)
        {
            var product = await _repo.GetById(id);

            if (product == null)
                return "Not found";

            if (product.ShopId != shopId)
                return "Unauthorized";

            if (await _repo.IsProductUsed(id))
                return "Used in sales";

            product.IsDeleted = true;

            await _repo.Delete(product);
            await _repo.SaveChanges();

            return "Deleted";
        }

        public async Task<string> AddStock(UpdateStockDto dto ,int shopId)
        {
            var product = await _repo.GetById(dto.ProductId);

            if (product.ShopId != shopId)
                return "Unauthorized";

            product.StockQuantity += dto.Quantity;

            await _repo.SaveChanges();

            return "Stock Added";
        }

        public async Task<string> ReduceStock(int productId,int quantity , int shopId)
        {
            var product = await _repo.GetById(productId);

            if (product.ShopId != shopId)
                return "Unauthorized";

            if (product.StockQuantity < quantity)
                return "Insufficient stock";

            product.StockQuantity -= quantity;

            await _repo.SaveChanges();
            return "Stock reduced";
        }

        public async Task<List<Product>> Search(string? name , int? categoryId, int shopId)
        {
            return await _repo.Search(name, categoryId, shopId);
        }
    }
}
