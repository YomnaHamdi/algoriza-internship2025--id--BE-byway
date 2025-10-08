using BywayProject.Data;
using BywayProject.DTOs;
using BywayProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BywayProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        //  Get all courses
        [HttpGet]
        [AllowAnonymous] 
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .ToListAsync();

            return Ok(courses);
        }

        // Get single course by id
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            return Ok(course);
        }

        //  Create new course (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCourseWithContents([FromBody] CourseDto courseDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var course = new Course
            {
                Name = courseDto.CourseName,
                Description = courseDto.Description,
                Price = decimal.Parse(courseDto.Cost),
                Rating = courseDto.Rating,
                Image = courseDto.CourseImage,
                CategoryId = courseDto.CategoryId,
                InstructorId = courseDto.InstructorId
            };

            foreach (var CourseContentDto in courseDto.Contents)
            {
                course.Contents.Add(new CourseContent
                {
                    Name = CourseContentDto.Name,
                    LectureNumber = CourseContentDto.LectureNumber,
                    Time = CourseContentDto.Time
                });
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(course);
        }


        // Update course (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] Course course)
        {
            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null) return NotFound();

            existingCourse.Name = course.Name;
            existingCourse.Description = course.Description;
            existingCourse.Price = course.Price;
            existingCourse.Rating = course.Rating;
            existingCourse.Image = course.Image;
            existingCourse.CategoryId = course.CategoryId;
            existingCourse.InstructorId = course.InstructorId;
            existingCourse.Level = course.Level;


            if (course.Contents != null)
            {
                _context.CourseContents.RemoveRange(_context.CourseContents.Where(c => c.CourseId == id));

                foreach (var content in course.Contents)
                {
                    content.CourseId = id;
                    _context.CourseContents.Add(content);
                }
            }

            await _context.SaveChangesAsync();

            return Ok(existingCourse);
        }


        //  Delete course (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Course deleted successfully" });
        }
    }
}
