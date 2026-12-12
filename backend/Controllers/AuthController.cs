using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.RateLimiting;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    // Log in an existing user
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(RegisterRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        var user = _context.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        // Verify the password
        var result = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        // Establish the user's identity
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        // Create the authentication cookie
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity)
        );

        return Ok(new { message = "Login successful." });
    }

    // Log out the current user
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return Ok(new { message = "Logout successful." });
    }

    // Check whether the user is logged in
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            email = User.Identity?.Name
        });
    }

    // Register a new user
    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        // Check if the email already exists
        if (_context.Users.Any(u => u.Email == email))
        {
            return Conflict(new { message = "Email already registered." });
        }

        // Create the user
        var user = new User
        {
            Email = email
        };

        // Securely hash the password
        user.PasswordHash = _passwordHasher.HashPassword(
            user, request.Password
        );

        // Save the user to MySQL
        _context.Users.Add(user);

        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            return StatusCode(500, new
            {
                message = "Unable to register account."
            });
        }

        return Ok(new { message = "Registration successful." });
    }
}

// Information required for registration
public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public string Password { get; set; } = "";
}