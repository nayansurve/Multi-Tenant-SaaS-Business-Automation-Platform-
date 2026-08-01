using InventorySalesSystem.Entities;

namespace InventorySalesSystem.Repositories
{
    public interface IUserRepository
    {
        Task Add(User user);
        Task<User?> GetByEmail(string email);
        Task<List<User>> GetByShop(int shopId);
        Task<User?> GetById(int id);
        Task Delete(User user);
        Task SaveChanges();
    }
}
