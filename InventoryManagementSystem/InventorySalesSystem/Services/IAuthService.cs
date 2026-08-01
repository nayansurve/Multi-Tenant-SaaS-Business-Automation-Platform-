using InventorySalesSystem.DTOs;
namespace InventorySalesSystem.Services
{
    public interface IAuthService
    {
        Task<string> Register(RegisterShopDto dto);
        Task<object> Login(LoginDto dto);
    }
}
