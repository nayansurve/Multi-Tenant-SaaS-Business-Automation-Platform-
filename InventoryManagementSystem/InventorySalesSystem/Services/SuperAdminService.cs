using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Helpers;
using InventorySalesSystem.Repositories;
namespace InventorySalesSystem.Services
{
    public class SuperAdminService : ISuperAdminService
    {
        private readonly ISuperAdminRepository _repo;
        private readonly IEmailService _emailService;

        public SuperAdminService(ISuperAdminRepository repo, IEmailService emailService)
        {
            _repo = repo;
            _emailService = emailService;
        }

        public async Task<List<Shop>> GetPendingShops()
        {
            return await _repo.GetPendingShops();
        }

        public async Task<List<Shop>> GetApprovedShops()
        {
            return await _repo.GetApprovedShops();
        }

        public async Task<List<Shop>> GetRejectedShops()
        {
            return await _repo.GetRejectedShops();
        }

        public async Task<string> ApproveShop(int shopId)
        {
            var shop = await _repo.GetShopById(shopId);

            if (shop == null)
                return "Shop Not Found";

            shop.Status = "Approved";

            await _repo.SaveChanges();

            //send email to shop owner
            var body = EmailTemplateHelper.ShopApprovedTemplate(
                shop.OwnerName,
                shop.ShopName
                );

            await _emailService.SendEmailAsync(
                shop.Email,
                "Shop Approved",
                body
                );
            return "Shop approved successfully";
        }

        public async Task<string> RejectShop(int shopId)
        {
            var shop = await _repo.GetShopById(shopId);

            if (shop == null)
                return "Shop not found";

            shop.Status = "Rejected";

            await _repo.SaveChanges();

            var body = EmailTemplateHelper.ShopRejectedTemplate(
                shop.OwnerName,
                shop.ShopName
                );

            await _emailService.SendEmailAsync(
                shop.Email,
                "Shop Rejected",
                body
                );

            return "Shop rejected successfully";
        }

        public async Task<string> CreateSuperAdmin(RegisterSuperAdminDto dto)
        {
            //Check if superadmin already exists
            var exists = await _repo.SuperAdminExists();

            if (exists)
                return "SuperAdmin already exists";

            //Hashing password
            var hashedPassword = PasswordHasher.Hash(dto.Password);

            //Create super admin
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = "SuperAdmin",
                ShopId = null
            };

            await _repo.AddUser(user);
            await _repo.SaveChanges();

            return "SuperAdmin created successfully";
        }
    }
}
