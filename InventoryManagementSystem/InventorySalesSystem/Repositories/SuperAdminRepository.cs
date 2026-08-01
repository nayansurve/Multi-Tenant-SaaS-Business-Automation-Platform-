using InventorySalesSystem.Data;
using InventorySalesSystem.Entities;
using Microsoft.EntityFrameworkCore;
namespace InventorySalesSystem.Repositories
{
    public class SuperAdminRepository : ISuperAdminRepository
    {
        private readonly AppDbContext _context;

        public SuperAdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Shop>> GetPendingShops()
        {
            return await _context.Shops
                .Where(s => s.Status == "Pending")
                .ToListAsync();
        }

        public async Task<List<Shop>> GetApprovedShops()
        {
            return await _context.Shops
                .Where(s => s.Status == "Approved")
                .ToListAsync();
        }

        public async Task<List<Shop>> GetRejectedShops()
        {
            return await _context.Shops
                .Where(s => s.Status == "Rejected")
                .ToListAsync();
        }

        public async Task<Shop?> GetShopById(int id)
        {
            return await _context.Shops.FindAsync(id);
        }

        public async Task<bool> SuperAdminExists()
        {
            return await _context.Users
                .AnyAsync(u => u.Role == "SuperAdmin");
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
