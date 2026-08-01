using InventorySalesSystem.Data;
using InventorySalesSystem.Entities;
using Microsoft.EntityFrameworkCore;
namespace InventorySalesSystem.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users
                   .Include(u => u.Shop)
                   .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task AddShop(Shop shop)
        {
            await _context.Shops.AddAsync(shop);
        }

        public async Task AddUser(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
