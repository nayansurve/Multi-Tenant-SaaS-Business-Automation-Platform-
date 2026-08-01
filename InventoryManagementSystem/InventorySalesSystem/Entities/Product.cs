namespace InventorySalesSystem.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
        public int ShopId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Category Category { get; set; }
        public Shop Shop { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
