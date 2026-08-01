namespace InventorySalesSystem.Entities
{
    public class Sale
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public int ShopId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
