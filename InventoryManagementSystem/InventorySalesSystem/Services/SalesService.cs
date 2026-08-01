using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Repositories;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Newtonsoft.Json;

namespace InventorySalesSystem.Services
{
    public class SalesService : ISalesService
    {
        private readonly ISalesRepository _repo;
        

        public SalesService(ISalesRepository repo )
        {
            _repo = repo;
        }

        public async Task<string> CreateSale(CreateSaleDto dto , int shopId)
        {
            if (dto.Items == null || !dto.Items.Any())
                return "No items provided";

            var json = JsonConvert.SerializeObject(dto.Items);

            try
            {
                await _repo.CreateSale(shopId, json);

                return "Sale completed successfully";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<List<Sale>> GetSales(int shopId)
        {
            return await _repo.GetSales(shopId);
        }

        public async Task<List<SaleDetailsDto>> GetSaleDetails(int saleId , int shopId)
        {
            return await _repo.GetSaleDetails(saleId, shopId);
        }

        public async Task<List<Product>> GetLowStock(int shopId)
        {
            return await _repo.GetLowStock(shopId);
        }
    }
}
