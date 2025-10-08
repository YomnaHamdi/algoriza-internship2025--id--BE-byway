namespace BywayProject.Models
{
    public class CartItem
    {
        public int Id { get; set; }                 
        public string UserId { get; set; } = null!; 
        public int CourseId { get; set; }           

        
        public Course? Course { get; set; }          
        public int Quantity { get; set; } = 1;      
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
