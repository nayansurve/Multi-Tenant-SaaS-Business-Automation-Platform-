using System.ComponentModel.DataAnnotations;
namespace InventorySalesSystem.DTOs
{
    public class RegisterShopDto
    {
        [Required]
        public string ShopName { get; set; }
        [Required]
        public string OwnerName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
