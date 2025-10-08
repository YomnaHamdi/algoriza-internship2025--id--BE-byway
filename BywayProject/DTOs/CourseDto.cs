namespace BywayProject.DTOs
{
    public class CourseDto
    {
        public string CourseName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Cost { get; set; } = null!;
        public double Rating { get; set; }
        public string CourseImage { get; set; } = null!;
        public int CategoryId { get; set; }
        public int InstructorId { get; set; }
        public List<CourseContentDto> Contents { get; set; } = new List<CourseContentDto>();
    }
}
