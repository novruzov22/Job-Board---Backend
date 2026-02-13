using System.ComponentModel.DataAnnotations;

namespace Kursello.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        public decimal? Budget { get; set; }
        public string? ImageUrl { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign keys
        public int CustomerId { get; set; }
        public int? AcceptedMasterId { get; set; }
        
        // Navigation properties
        public User Customer { get; set; } = null!;
        public Master? AcceptedMaster { get; set; }
        public ICollection<OrderResponse> Responses { get; set; } = new List<OrderResponse>();
    }
    
    public enum OrderStatus
    {
        Open,
        InProgress,
        Completed,
        Cancelled
    }
}