namespace InventorySalesSystem.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ShopId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Shop Shop { get; set; }
    }
}
