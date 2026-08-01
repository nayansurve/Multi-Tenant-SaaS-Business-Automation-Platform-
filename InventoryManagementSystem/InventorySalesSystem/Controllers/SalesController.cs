using InventorySalesSystem.DTOs;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers
{
    [Authorize(Roles = "Admin , Staff")]
    [ApiController]
    [Route("api/sales")]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _service;

        public SalesController(ISalesService service)
        {
            _service = service;
        }

        private int GetShopId()
        {
            return int.Parse(User.FindFirst("ShopId").Value);
        }

        //URl : POST/api/sales
        // Create Sale
        [HttpPost]
        public async Task<IActionResult> CreateSale(CreateSaleDto dto)
        {
            return Ok(await _service.CreateSale(dto, GetShopId()));
        }

        //URl : GET/api/sales/
        //Sales History
        [HttpGet]
        public async Task<IActionResult> GetSales()
        {
            return Ok(await _service.GetSales(GetShopId()));
        }

        //URl : GET/api/sales/{saleId}
        //Sale details
        [HttpGet("{saleId}")]
        public async Task<IActionResult> GetDetails(int saleId)
        {
            return Ok(await _service.GetSaleDetails(saleId , GetShopId()));
        }

        //URl : GEt/api/sales/low-stock
        //Get Low Stock Products
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            return Ok(await _service.GetLowStock(GetShopId()));
        }

    }
}
