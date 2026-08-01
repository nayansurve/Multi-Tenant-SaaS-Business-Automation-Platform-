using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers
{
    public class TestController : ControllerBase
    {
        //URl: GET/api/test/secure
        [Authorize]
        [HttpGet("secure")]
        public IActionResult GetSecure()
        {
            var userId = User.FindFirst("UserId")?.Value;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var shopId = User.FindFirst("ShopId")?.Value;

            return Ok(new
            {
                Message = "You are authorized",
                UserId = userId,
                Role = role,
                ShopId = shopId,
            });   
        }
    }
}
