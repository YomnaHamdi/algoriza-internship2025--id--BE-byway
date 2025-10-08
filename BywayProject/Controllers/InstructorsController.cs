using BywayProject.Data;
using BywayProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BywayProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public InstructorsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        //  Get all instructors
        [HttpGet]
        [AllowAnonymous] 
        public async Task<IActionResult> GetInstructors()
        {
            var instructors = await _context.Instructors
                .Include(i => i.Courses)
                .ToListAsync();

            return Ok(instructors);
        }

        //  Get single instructor by id
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetInstructor(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null) return NotFound();

            return Ok(instructor);
        }

        //  Create new instructor (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateInstructor([FromForm] Instructor instructor, IFormFile? file)
        {
            if (file != null)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                instructor.Image = $"/uploads/{uniqueFileName}";


            }

            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();

            return Ok(instructor);
        }


        //  Update instructor (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateInstructor(int id, [FromForm] Instructor instructor, IFormFile? file)
        {
            var existing = await _context.Instructors.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = instructor.Name;
            existing.JobTitle = instructor.JobTitle;
            existing.Bio = instructor.Bio;
            existing.Rating = instructor.Rating;

            if (file != null)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                existing.Image = $"/uploads/{uniqueFileName}";
            }

            _context.Instructors.Update(existing);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Instructor updated successfully",
                data = existing
            });
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .ThenInclude(c => c.Purchases) 
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound();

            
            bool hasPurchasedCourses = instructor.Courses.Any(c => c.Purchases.Any());
            if (hasPurchasedCourses)
            {
                return BadRequest(new
                {
                    message = "This instructor cannot be deleted because some courses have been purchased."
                });
            }

            
            if (instructor.Courses.Any())
            {
                _context.Courses.RemoveRange(instructor.Courses);
            }

            
            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Instructor deleted successfully" });
        }

    }
}
