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
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //  Get current user's cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.Course)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            return Ok(cart);
        }

        //  Add course to cart
        [Authorize]
        [HttpPost("{courseId}")]
        public async Task<IActionResult> AddToCart(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return NotFound(new { message = "Course not found" });

            var exists = await _context.Carts
                .AnyAsync(c => c.CourseId == courseId && c.UserId == user.Id);

            if (exists) return BadRequest(new { message = "Course already in cart" });

            var cartItem = new Cart
            {
                UserId = user.Id,
                CourseId = courseId
            };

            _context.Carts.Add(cartItem);
            await _context.SaveChangesAsync();

            return Ok(cartItem);
        }


        //  Remove course from cart
        [HttpDelete("{courseId}")]
        public async Task<IActionResult> RemoveFromCart(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.CourseId == courseId && c.UserId == user.Id);

            if (cartItem == null) return NotFound();

            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Course removed from cart" });
        }
    }
}
