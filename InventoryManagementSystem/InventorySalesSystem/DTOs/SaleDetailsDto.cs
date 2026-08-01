namespace InventorySalesSystem.DTOs
{
    public class SaleDetailsDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtTime { get; set; }
    }
}
