using InventorySalesSystem.DTOs;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        private int GetShopId()
        {
            return int.Parse(User.FindFirst("ShopId").Value);
        }

        //URl : POST/api/users
        [HttpPost]
        public async Task<IActionResult> CreateStaff(CreateStaffDto dto)
        {
            return Ok(await _service.CreateStaff(dto, GetShopId()));
        }

        //URl : GET/api/users
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _service.GetUsers(GetShopId()));
        }

        //URl : DELETE/api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            return Ok(await _service.DeleteUser(id , GetShopId()));
        }
    }
}
