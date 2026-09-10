using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms; // Or System.Windows for WPF
using THOK.api.Models;

namespace THOK.admin.Data;

public static class DataManagement
{
    // Best Practice: Configure BaseAddress on HttpClient
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5082/")
    };

    private static readonly List<Product> _products = new();

    public static async Task LoadProductDataAsync(int maxRetries = 3)
    {
        int attempts = 0;
        bool isProductsLoaded = false;

        while (!isProductsLoaded && attempts < maxRetries)
        {
            try
            {
                attempts++;

                var products = await _httpClient.GetFromJsonAsync<List<Product>>("api/Products");

                if (products != null)
                {
                    _products.Clear();
                    _products.AddRange(products);
                    isProductsLoaded = true;
                }
            }
            catch (HttpRequestException ex)
            {
                if (attempts >= maxRetries)
                {
                    MessageBox.Show(
                        $"Failed to connect to the API after {maxRetries} attempts.\nPlease ensure the server is running.\n\nError: {ex.Message}",
                        "Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                else
                {
                    await Task.Delay(3000);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
            }
        }
    }
    public static async Task<Product?> GetProductByIdAsync(int id)
    {
        try
        {
            var product = await _httpClient.GetFromJsonAsync<Product>($"api/Products/{id}");
            return product;
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Failed to retrieve product with ID {id}.\nError: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }
    public static async Task<List<Product>?> GetProductsByTypeAsync(string type)
    {
        try
        {
            var products = await _httpClient.GetFromJsonAsync<List<Product>>($"api/Products/{type}");
            return products;
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Failed to retrieve products of type '{type}'.\nError: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }
    public static async Task<bool> CreateProductAsync(Product product)
    {
        _products.Add(product);
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products", _products);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Failed to create product.\nError: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public static List<Product> GetProducts()
    {
        return _products.ToList();
    }

    internal static async Task SaveBatchAsync(List<Product> products)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/Products/batch", products);
       if(!response.IsSuccessStatusCode)
       {
            MessageBox.Show($"Failed to save products batch.\nError: {response.ReasonPhrase}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}