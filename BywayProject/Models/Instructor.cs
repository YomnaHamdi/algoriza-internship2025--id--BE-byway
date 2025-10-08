using System.Text.Json.Serialization;

namespace BywayProject.Models
{
    public class Instructor
    {
        public int Id { get; set; }                 
        public string Name { get; set; } = null!;    
        public string? JobTitle { get; set; }
        [JsonPropertyName("bio")]
        public string? Bio { get; set; }             
        public string? Image { get; set; }
        public int Rating { get; set; } = 0;

        public ICollection<Course>? Courses { get; set; }
    }
}
