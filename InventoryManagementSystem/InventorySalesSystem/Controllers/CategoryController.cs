using InventorySalesSystem.DTOs;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        private int GetShopId()
        {
            return int.Parse(User.FindFirst("ShopId").Value);
        }

        //URl : POST/api/categories
        // Create Category
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            return Ok(await _service.CreateCategory(dto, GetShopId()));
        }

        //URl : GET/api/categories
        //Get Categories
        [Authorize(Roles = "Admin , Staff")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetCategories(GetShopId()));
        }

        // URl: PUT/api/categories/{id}
        // Update Category
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            return Ok(await _service.UpdateCategory(id, dto, GetShopId()));
        }

        //URl : DELETE/api/categories/{id}
        //Delete Category
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _service.DeleteCategory(id, GetShopId()));
        }
    }
}
