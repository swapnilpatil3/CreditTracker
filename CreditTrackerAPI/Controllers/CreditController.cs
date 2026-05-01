using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CreditTrackerAPI.Data;
using CreditTrackerAPI.Models;

namespace CreditTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CreditController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ POST: Add Credit
        [HttpPost]
        public async Task<IActionResult> AddCredit(Credit credit)
        {
            // Check if User exists
            var user = await _context.Users.FindAsync(credit.UserId);

            if (user == null)
            {
                return BadRequest("Invalid UserId");
            }

            _context.Credits.Add(credit);
            await _context.SaveChangesAsync();

            return Ok(credit);
        }

        // ✅ GET: Get all credits
        [HttpGet]
        public async Task<IActionResult> GetCredits()
        {
            var credits = await _context.Credits.ToListAsync();
            return Ok(credits);
        }

        // ✅ GET: Credits by UserId
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCreditsByUser(int userId)
        {
            var credits = await _context.Credits
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return Ok(credits);
        }
    }
}