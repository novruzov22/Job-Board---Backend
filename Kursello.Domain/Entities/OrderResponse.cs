namespace Kursello.Domain.Entities
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public decimal ProposedPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign keys
        public int OrderId { get; set; }
        public int MasterId { get; set; }
        
        // Navigation properties
        public Order Order { get; set; } = null!;
        public Master Master { get; set; } = null!;
    }
}