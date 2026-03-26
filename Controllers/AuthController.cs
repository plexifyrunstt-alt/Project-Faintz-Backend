using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Faintz_Backend.Data;
using Project_Faintz_Backend.Models;

namespace Project_Faintz_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                return BadRequest("Username required");

            var existing = await _context.Users
                .FirstOrDefaultAsync(x => x.DiscordId == request.DiscordId);

            if (existing != null)
                return BadRequest("Already registered");

            var username = request.Username.Trim();

            if (await _context.Users.AnyAsync(x => x.Username.ToLower() == username.ToLower()))
                return BadRequest("Username taken");

            var email = GenerateEmail();
            var password = GeneratePassword();

            var user = new User
            {
                DiscordId = request.DiscordId,
                DiscordUsername = request.DiscordUsername,
                Username = username,
                Email = email,
                Password = password,
                IsAdmin = !await _context.Users.AnyAsync(),
                IsBanned = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Username,
                user.Email,
                Password = password,
                user.IsAdmin
            });
        }

        [HttpPost("details")]
        public async Task<IActionResult> Details([FromBody] DetailsRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.DiscordId == request.DiscordId);

            if (user == null)
                return NotFound("Account not found");

            return Ok(user);
        }

        [HttpPost("ban")]
        public async Task<IActionResult> Ban([FromBody] BanRequest request)
        {
            var admin = await _context.Users
                .FirstOrDefaultAsync(x => x.DiscordId == request.RequesterDiscordId);

            if (admin == null || !admin.IsAdmin)
                return Forbid();

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username.ToLower() == request.Username.ToLower());

            if (user == null)
                return NotFound("User not found");

            user.IsBanned = true;
            await _context.SaveChangesAsync();

            return Ok($"{user.Username} banned");
        }

        [HttpPost("accounts")]
        public async Task<IActionResult> Accounts([FromBody] AdminRequest request)
        {
            var admin = await _context.Users
                .FirstOrDefaultAsync(x => x.DiscordId == request.RequesterDiscordId);

            if (admin == null || !admin.IsAdmin)
                return Forbid();

            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        private string GenerateEmail()
        {
            return $"{Guid.NewGuid().ToString("N").Substring(0, 8)}@faintz.com";
        }

        private string GeneratePassword()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 12);
        }
    }

    public class RegisterRequest
    {
        public string DiscordId { get; set; } = string.Empty;
        public string DiscordUsername { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }

    public class DetailsRequest
    {
        public string DiscordId { get; set; } = string.Empty;
    }

    public class BanRequest
    {
        public string RequesterDiscordId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }

    public class AdminRequest
    {
        public string RequesterDiscordId { get; set; } = string.Empty;
    }
}