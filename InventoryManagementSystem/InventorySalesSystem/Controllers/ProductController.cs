using InventorySalesSystem.DTOs;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers
{
    
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        private int GetShopId()
        {
            return int.Parse(User.FindFirst("ShopId").Value);
        }

        //URl : POST/api/products
        //Create product
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var result = await _service.Create(dto , GetShopId());
            return Ok(new { message = result });
        }

        //URl : GET/api/products
        //Get all products(shop-based)
        [Authorize(Roles = "Admin , Staff")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll(GetShopId()));
        }

        //URl : PUT/api/products
        //Update products
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductDto dto)
        {
            var result = await _service.Update(dto, GetShopId());
            return Ok(new { message = result });
        }

        //URl : DELETE/api/products/{id}
        //Delete product
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id , GetShopId());
            return Ok(new { message = result });
        }

        //URl : POST/api/products/add-stock
        //Add Stock
        [Authorize(Roles = "Admin")]
        [HttpPost("add-stock")]
        public async Task<IActionResult> AddStock([FromBody] UpdateStockDto dto)
        {
            var result = await _service.AddStock(dto, GetShopId());
            return Ok(new { message = result });
        }

        //URl : POST/api/products/reduce-stock
        //Reduce stock
        [Authorize(Roles = "Admin")]
        [HttpPost("reduce-stock")]
        public async Task<IActionResult> ReduceStock([FromBody] UpdateStockDto dto)
        {
            var result = await _service.ReduceStock(dto.ProductId, dto.Quantity, GetShopId());
            return Ok(new { message = result });
        }

        //URl : GET/api/products/search?name=abc&categoryId=1
        //Search and filter products
        [Authorize(Roles = "Admin")]
        [HttpGet("search")]
        public async Task<IActionResult> Search(string? name , int? categoryId)
        {
            var data = await _service.Search(name , categoryId , GetShopId());
            return Ok(new
            {
                count = data.Count,
                data = data
            });
        }
    }
}
