using BywayProject.DTOs;
using BywayProject.Models;
using BywayProject.Data; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BywayProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckoutController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Post([FromBody] CheckoutDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            if (dto.Cart == null || !dto.Cart.Any())
                return BadRequest(new { success = false, message = "Cart is empty" });

            var total = dto.Cart.Sum(c => c.Price * c.Quantity);
            var tax = total * 0.15m;
            var grandTotal = total + tax;

            var order = new Order
            {
                UserId = userId,
                Total = grandTotal,
                CreatedAt = DateTime.UtcNow,
                Items = dto.Cart.Select(c => new OrderItem
                {
                    CourseId = c.CourseId,
                    Price = c.Price,
                    Quantity = c.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, orderId = order.Id });
        }
    }
}
