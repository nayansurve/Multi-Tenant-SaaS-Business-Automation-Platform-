using InventorySalesSystem.Data;
using InventorySalesSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<List<User>> GetByShop(int shopId)
        {
            return await _context.Users.Where(x => x.ShopId == shopId && x.Role == "Staff").ToListAsync();
        }

        public async Task<User?> GetById(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task Delete(User user)
        {
            _context.Users.Remove(user);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
