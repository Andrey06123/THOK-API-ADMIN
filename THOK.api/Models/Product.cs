namespace THOK.api.Models;

public class Product
{
    public int Id { get; set; }
    public string? Type { get; set; }
    public string? Slug { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? SubTitle { get; set; }
    public float? Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public string? Image { get; set; }
    public List<string> Images { get; set; } = new();

    public List<OrderItem> OrderItems { get; set; } = new();
    public List<CartItem> CartItems { get; set; } = new();
}

