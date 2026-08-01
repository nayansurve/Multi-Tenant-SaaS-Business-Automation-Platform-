using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Services
{
    public interface IUserService
    {
        Task<string> CreateStaff(CreateStaffDto dto, int shopId);
        Task<List<User>> GetUsers(int shopId);
        Task<string> DeleteUser(int id, int shopId);
    }
}
