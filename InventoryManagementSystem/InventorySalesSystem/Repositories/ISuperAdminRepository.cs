using InventorySalesSystem.Entities;
namespace InventorySalesSystem.Repositories
{
    public interface ISuperAdminRepository
    {
        Task<List<Shop>> GetPendingShops();
        Task<List<Shop>> GetApprovedShops();
        Task<List<Shop>> GetRejectedShops();
        Task<Shop?> GetShopById(int id);
        Task SaveChanges();
        Task<bool> SuperAdminExists();
        Task AddUser(User user);

    }
}
