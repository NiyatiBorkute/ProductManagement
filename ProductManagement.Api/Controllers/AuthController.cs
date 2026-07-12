using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;

    public AuthController(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login(string username, string password)
    {
        // Demo login (replace with database validation later)
        if (username == "admin" && password == "admin123")
        {
            var token = _jwtService.GenerateToken(username);

            return Ok(new
            {
                AccessToken = token
            });
        }

        return Unauthorized();
    }
    [HttpPost("refresh")]
    public IActionResult RefreshToken(RefreshTokenRequest request)
    {
        // Validate refresh token from database

        // Generate new access token

        // Return new token

        return Ok(new
        {
            accessToken = _jwtService.GenerateToken("admin")
        });
    }
}