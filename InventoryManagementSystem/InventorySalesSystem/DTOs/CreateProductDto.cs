namespace InventorySalesSystem.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
    }
}
