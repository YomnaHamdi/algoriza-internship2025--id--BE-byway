using BywayProject.Data;
using BywayProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BywayProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "User")] 
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //  Create order (Checkout)
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            

            var cartItems = await _context.Carts
                .Include(c => c.Course)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest(new { message = "Cart is empty" });

            
            var order = new Order
            {
                UserId = user.Id,
                Total = cartItems.Sum(c => c.Course.Price),
                Items = cartItems.Select(c => new OrderItem
                {
                    CourseId = c.CourseId,
                    Price = c.Course.Price
                }).ToList()
            };

            _context.Orders.Add(order);

            
            _context.Carts.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return Ok(order);
        }

        //  Get user's orders
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var orders = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Course)
                .Where(o => o.UserId == user.Id)
                .ToListAsync();

            return Ok(orders);
        }
    }
}
