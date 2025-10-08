using BywayProject.Models;

public class Purchase
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.Now;
    public decimal Price { get; set; }
}
