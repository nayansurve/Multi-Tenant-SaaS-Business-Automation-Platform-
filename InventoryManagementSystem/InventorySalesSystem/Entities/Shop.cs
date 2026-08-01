namespace InventorySalesSystem.Entities
{
    public class Shop
    {
        public int Id { get; set; }
        public string ShopName { get; set; }
        public string OwnerName { get; set; }
        public string Email {  get; set; }

        public string Status { get; set; }  // Pending / Approved / Rejected
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
