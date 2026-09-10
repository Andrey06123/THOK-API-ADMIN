using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using THOK.api.Data;
using THOK.api.Models;

namespace THOK.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetProduct()
    {
        var products = await _context.Products.ToListAsync();
        return Ok(products);
    }
    [HttpPost("batch")]
    public async Task<IActionResult> SaveBatch([FromBody] List<Product> incomingProducts)
    {
        foreach(var product in incomingProducts)
        {
            if(product.Id == 0)
            {
                _context.Products.Add(product);
            }
            else
            {
                _context.Products.Update(product);
            }
        }
        await _context.SaveChangesAsync();
        return Ok();
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<List<Product>>> GetProduct(int id) 
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    //[HttpGet("{type}")]
    //public async Task<ActionResult<List<Product>>> GetProductByType(string type)
    //{
    //    var products = await _context.Products
    //        .Where(p => p.Type == type)
    //        .ToListAsync();
    //    if (products == null || products.Count == 0)
    //        return NotFound();
    //    return Ok(products);
    //}
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            product
        );
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (id != product.Id)
            return BadRequest();

        _context.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
