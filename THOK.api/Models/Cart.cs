namespace THOK.api.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public Guid CustomerId { get; set; }
        public User Customer { get; set; } = null!;
        public List<CartItem>? Items { get; set; } = new ();
    }
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
