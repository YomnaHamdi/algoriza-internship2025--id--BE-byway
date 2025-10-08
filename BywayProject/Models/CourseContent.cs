using BywayProject.Models;

public class CourseContent
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;         
    public int LectureNumber { get; set; }           
    public string Time { get; set; } = null!;      
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}
