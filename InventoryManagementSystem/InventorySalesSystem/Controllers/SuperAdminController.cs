using Microsoft.AspNetCore.Mvc;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using InventorySalesSystem.DTOs;

namespace InventorySalesSystem.Controllers
{
    [ApiController]
    [Route("api/superadmin")]
    public class SuperAdminController : ControllerBase
    {
        private readonly ISuperAdminService _service;

        public SuperAdminController(ISuperAdminService service)
        {
            _service = service;
        }

        //URl : GET/api/superadmin/pending-shops
        //Get Pending shops
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("pending-shops")]
        public async Task<IActionResult> GetPendingShops()
        {
            var result = await _service.GetPendingShops();
            return Ok(result);
        }

        //URl : GET/api/superadmin/approved-shops
        //Get all approved shops
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("approved-shops")]
        public async Task<IActionResult> GetApprovedShops()
        {
            var result = await _service.GetApprovedShops();
            return Ok(result);
        }

        //URl : GET/api/superadmin/rejected-shops
        //Get all rejected shops
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("rejected-shops")]
        public async Task<IActionResult> GetRejectedShops()
        {
            var result = await _service.GetRejectedShops();
            return Ok(result);
        }

        //URl : POST/api/superadmin/approve/{id}
        //Approve a shop
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _service.ApproveShop(id);
            return Ok(result);
        }

        //URl : GET/api/superadmin/reject/{id}
        //Reject a shop
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _service.RejectShop(id);
            return Ok(result);
        }

        //URl : POST/api/superadmin/create
        //Create superAdmin only once

        [HttpPost("create")]
        public async Task<IActionResult> CreateSuperAdmin([FromBody] RegisterSuperAdminDto dto)
        {
            var result = await _service.CreateSuperAdmin(dto);
            return Ok(result);
        }
    }
}
