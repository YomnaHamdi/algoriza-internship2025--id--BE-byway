namespace BywayProject.Models
{
    public class Course
    {
        public int Id { get; set; }                
        public string Name { get; set; } = null!; 
        public string? Description { get; set; }  
        public decimal Price { get; set; }        
        public double Rating { get; set; }       
        public string? Image { get; set; }

        public int CategoryId { get; set; }       
        public Category? Category { get; set; }   

        public int InstructorId { get; set; }     
        public Instructor? Instructor { get; set; }
        public int? TotalHours { get; set; }
        public string? Level { get; set; }

        public ICollection<CourseContent> Contents { get; set; } = new List<CourseContent>();


        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();


    }
}
