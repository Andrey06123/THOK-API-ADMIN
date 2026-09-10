using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using THOK.api.Data;
using THOK.api.Models;

namespace THOK.api.Controllers
{
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context) 
        {
            _context = context;
        }
        [HttpPost("Cart")]
        public async Task<ActionResult<Cart>> CreateCart(Cart cart)
        {
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetCart),
                new { id = cart.Id },
                cart
            );
        }
        [HttpGet("Cart/{id}")]
        public async Task<ActionResult<Cart>> GetCart(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }
            return Ok(cart);
        }
    }
}
