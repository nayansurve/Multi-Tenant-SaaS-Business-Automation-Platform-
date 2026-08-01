using InventorySalesSystem.Data;
using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Repositories
{
    public class SalesRepository : ISalesRepository
    {
        private readonly AppDbContext _context;

        public SalesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateSale(int shopId , string json)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC CreateSale @ShopId , @Items",
                new SqlParameter("@ShopId", shopId),
                new SqlParameter("@Items", json)
                );
        }

        public async Task<List<Sale>> GetSales(int shopId)
        {
            return await _context.Sales
                .FromSqlRaw("EXEC GetSalesByShop @ShopId",
                new SqlParameter("@ShopId",shopId))
                .ToListAsync();
        }

        public async Task<List<SaleDetailsDto>> GetSaleDetails(int saleId , int shopId)
        {
            return await _context.SalesDetails
                .FromSqlRaw("EXEC GetSaleDetails @SaleId , @ShopId",
                new SqlParameter("@SaleId" , saleId),
                new SqlParameter("@ShopId" , shopId))
                .ToListAsync();
        }

        public async Task<List<Product>> GetLowStock(int shopId)
        {
            return await _context.Products
                .FromSqlRaw("EXEC GetLowStockProducts @ShopId",
                new SqlParameter("@ShopId" , shopId))
                .ToListAsync();
        }
    }
}
