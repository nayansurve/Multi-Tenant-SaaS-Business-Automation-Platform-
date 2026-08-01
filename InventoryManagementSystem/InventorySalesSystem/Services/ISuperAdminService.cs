using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
namespace InventorySalesSystem.Services
{
    public interface ISuperAdminService
    {
        Task<List<Shop>> GetPendingShops();
        Task<List<Shop>> GetApprovedShops();
        Task<List<Shop>> GetRejectedShops();
        Task<string> ApproveShop(int shopId);
        Task<string> RejectShop(int shopId);
        Task<string> CreateSuperAdmin(RegisterSuperAdminDto dto);
    }
}
