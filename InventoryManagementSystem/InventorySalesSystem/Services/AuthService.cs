using InventorySalesSystem.DTOs;
using InventorySalesSystem.Entities;
using InventorySalesSystem.Helpers;
using InventorySalesSystem.Repositories;

namespace InventorySalesSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly JwtHelper _jwt;
        private readonly IEmailService _emailService;

        public AuthService(IAuthRepository repo,JwtHelper jwt, IEmailService emailService)
        {
            _repo = repo;
            _jwt = jwt;
            _emailService = emailService;
        }

        public async Task<string> Register(RegisterShopDto dto)
        {
            var existingUser = await _repo.GetUserByEmail(dto.Email);

            if (existingUser != null)
                return "Email already exists";

            var hashedPassword = PasswordHasher.Hash(dto.Password);

            var shop = new Shop
            {
                ShopName = dto.ShopName,
                OwnerName = dto.OwnerName,
                Email = dto.Email,
                Status = "Pending"
            };

            await _repo.AddShop(shop);
            await _repo.SaveChanges();

            var user = new User
            {
                Name = dto.OwnerName,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = "Admin",
                ShopId = shop.Id,
                CreatedAt = DateTime.UtcNow,
            };

            await _repo.AddUser(user);
            await _repo.SaveChanges();

            var body = EmailTemplateHelper.ShopRegistrationTemplate(
                shop.ShopName,
                shop.OwnerName,
                shop.Email
                );

            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendEmailAsync(
                        "sarthakwalake7424@gmail.com",
                        "New Shop Registration Request",
                        body
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Email failed: " + ex.Message);
                }
            });

            return "Shop registered. Waiting for approval..";
        }

        public async Task<object> Login(LoginDto dto)
        {

            try
            {
                var user = await _repo.GetUserByEmail(dto.Email);

                if (user == null)
                    return new { status = "Error", message = "Invalid email or password" };

                if (!PasswordHasher.Verify(dto.Password, user.PasswordHash))
                    return new { status = "Error", message = "Invalid email or password" };

                if (user.Role != "SuperAdmin")
                {
                    if (user.Shop == null || user.Shop.Status != "Approved")
                        return new { status = "Pending", message = "Shop is not approved yet" };
                }

                var token = _jwt.GenerateToken(user);

                return new
                {
                    token = token,
                    status = "Approved",
                    role = user.Role,
                    message = "Login successfull"
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    status = "Error",
                    message = ex.Message 
                };
            }
        }
    }
}
