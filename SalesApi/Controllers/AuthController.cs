using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApi.Data;
using SalesApi.Models;
using SalesApi.Services;

namespace SalesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly SalesContext _db;
        private readonly IJwtService _jwtService;

        public AuthController(SalesContext db, IJwtService jwtService)
        {
            _db = db;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Models.RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check duplicates
            var existing = await _db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email || u.Username == request.Username);

            if (existing != null)
                return BadRequest("Email or Username already exists.");

            // Hash password
            var (hash, salt) = PasswordHelper.HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                Username = request.Username,
                Password = hash,
                Salt = salt,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { user.Id, user.Username, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Models.LoginRequest request)
        {
            // Find user
            var user = await _db.Users
                .FirstOrDefaultAsync(u => (u.Username == request.Email || u.Email == request.Email)
                                       && u.IsActive);

            if (user == null)
                return Unauthorized("Invalid credentials.");

            // Verify password
            if (!PasswordHelper.VerifyPassword(request.Password, user.Password, user.Salt))
                return Unauthorized("Invalid credentials.");

            // Generate JWT
            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = token,
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email
            });
        }
    }
}
