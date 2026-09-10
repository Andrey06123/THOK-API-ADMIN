using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using THOK.api.Data;
using THOK.api.Models;
using THOK.api.Models.DTOs;
using THOK.api.Models.DTOS;
using THOK.api.Services;

namespace THOK.api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext context, TokenService tokenService) 
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var existingUser = await _context.Users
                           .FirstOrDefaultAsync(u => u.Email == dto.Email);
        
        if (existingUser != null)
        {
            return BadRequest("Email is already registered.");
        }

        var user = new User
        {
            Email = dto.Email,
            Name = dto.Name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok("User registered successfully.");
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == dto.Email);


        if (existingUser == null)
            return Unauthorized();


        bool passwordValid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                existingUser.PasswordHash
            );


        if (!passwordValid)
            return Unauthorized();

        var token = _tokenService.CreateToken(existingUser);

        return Ok(new 
        {
            token,
            user = new 
            {
                existingUser.Id,
                existingUser.Email,
                existingUser.Name,
                existingUser.Role
            }
        });

    }
}
