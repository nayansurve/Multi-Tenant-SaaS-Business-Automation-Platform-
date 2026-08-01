using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Helpers;
using InventorySalesSystem.Repositories;

namespace InventorySalesSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> CreateStaff(CreateStaffDto dto , int shopId)
        {
            //Validation
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return "Invalid data";

            var existing = await _repo.GetByEmail(dto.Email);
            if (existing != null)
                return "Email already exists";

            //Hashing password
            var hashedPassword = PasswordHasher.Hash(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = "Staff",
                ShopId = shopId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.Add(user);
            await _repo.SaveChanges();

            return "Staff created successfully";
        }

        public async Task<List<User>> GetUsers(int shopId)
        {
            return await _repo.GetByShop(shopId);
        }

        public async Task<string> DeleteUser(int id , int shopId)
        {
            var user = await _repo.GetById(id);

            if (user == null || user.ShopId != shopId)
                return "User not found";

            //Prevent admin delete
            if (user.Role == "Admin")
                return "Cannot delete Admin";

            await _repo.Delete(user);
            await _repo.SaveChanges();

            return "User Deleted";
        }
    }
}
