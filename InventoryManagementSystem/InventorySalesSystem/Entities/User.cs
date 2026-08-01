namespace InventorySalesSystem.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public int? ShopId { get; set; }
        public DateTime CreatedAt { get; set; }
        public Shop Shop { get; set; }
    }
}
