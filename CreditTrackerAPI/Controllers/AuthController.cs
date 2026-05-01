using Microsoft.AspNetCore.Mvc;
using CreditTrackerAPI.Data;
using CreditTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CreditTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User login)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserName == login.UserName &&
                    x.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(user);
        }
    }
}