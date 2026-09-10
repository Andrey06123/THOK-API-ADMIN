using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using THOK.api.Models;

namespace THOK.api.Data;

public static class ProductSeeder
{
    public static async Task SeedProducts(AppDbContext context)
    {
        // Remove all existing products
        context.Products.RemoveRange(context.Products);

        await context.SaveChangesAsync();

        await context.Database.ExecuteSqlRawAsync(
            "ALTER SEQUENCE \"Products_Id_seq\" RESTART WITH 1"
        );

        var json = File.ReadAllText("Seed/products.json");

        var products = JsonSerializer.Deserialize<List<Product>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (products == null)
        {
            Console.WriteLine("No products found");
            return;
        }

        await context.Products.AddRangeAsync(products);

        await context.SaveChangesAsync();

        Console.WriteLine($"Seeded {products.Count} products");
    }
}