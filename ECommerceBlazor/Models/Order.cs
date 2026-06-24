namespace ECommerceBlazor.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public Product? Product { get; set; }
        public decimal TotalPrice => (Product?.Price ?? 0) * Quantity;
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
