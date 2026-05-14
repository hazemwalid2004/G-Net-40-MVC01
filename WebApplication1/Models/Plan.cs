namespace WebApplication1.Models
{
    public class Plan
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public Decimal Price { get; set; }
        public int DurationDays { get; set; }
        public Boolean IsActive { get; set; }
    }
}
