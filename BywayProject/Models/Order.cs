namespace BywayProject.Models
{
    public class Order
    {
        public int Id { get; set; }                  
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public decimal Total { get; set; }           
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<OrderItem>? Items { get; set; }
    }
}
