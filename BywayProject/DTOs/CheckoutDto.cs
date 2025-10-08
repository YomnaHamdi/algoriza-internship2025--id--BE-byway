namespace BywayProject.DTOs
{
    public class CheckoutDto
    {
        public List<CartCourseDto> Cart { get; set; } = new();
        public PaymentDataDto PaymentData { get; set; } = new();
    }

    public class CartCourseDto
    {
        public int CourseId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class PaymentDataDto
    {
        public string Country { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string CardName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string ExpiryDate { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
    }

}
