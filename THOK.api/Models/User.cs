namespace THOK.api.Models;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? PasswordHash { get; set; }
    public string Role { get; set; } = "User";

    public List<Cart> Carts { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
