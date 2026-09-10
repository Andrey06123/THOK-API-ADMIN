namespace THOK.api.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Completed,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }

        public Guid CustomerId { get; set; }
        public User Customer { get; set; } = null!;

        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerAddress { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public List<OrderItem> Items { get; set; } = new();

        public OrderStatus CurrentOrderStatus { get; set; }
            = OrderStatus.Pending;

        public decimal TotalAmount { get; set; }
    }
}