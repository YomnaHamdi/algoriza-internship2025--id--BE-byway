
using BywayProject.Data;
using BywayProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BywayProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PurchaseController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ 1. شراء جميع العناصر فى السلة (Checkout)
        [Authorize]
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User not found" });

            var cartItems = await _context.Carts
                .Where(c => c.UserId == userId)
                .Include(c => c.Course)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest(new { message = "Cart is empty" });

            foreach (var item in cartItems)
            {
                var purchase = new Purchase
                {
                    UserId = userId,
                    CourseId = item.CourseId,
                    Price = item.Course.Price,
                    PurchaseDate = DateTime.Now
                };

                _context.Purchases.Add(purchase);
            }

            
            _context.Carts.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Purchase successful" });
        }

        
        [Authorize]
        [HttpGet("my-purchases")]
        public async Task<IActionResult> GetMyPurchases()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User not found" });

            var purchases = await _context.Purchases
                .Where(p => p.UserId == userId)
                .Include(p => p.Course)
                .Select(p => new
                {
                    p.Id,
                    p.Course.Name,
                    p.Course.Description,
                    p.Price,
                    p.PurchaseDate
                })
                .ToListAsync();

            return Ok(purchases);
        }

        
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllPurchases()
        {
            var purchases = await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Course)
                .Select(p => new
                {
                    p.Id,
                    UserName = p.User.UserName,
                    CourseTitle = p.Course.Name,
                    p.Price,
                    p.PurchaseDate
                })
                .ToListAsync();

            return Ok(purchases);
        }
    }
}
