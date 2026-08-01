using InventorySalesSystem.Entities;
namespace InventorySalesSystem.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task AddShop(Shop shop);
        Task AddUser(User user);
        Task SaveChanges();
    }
}
