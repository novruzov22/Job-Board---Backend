namespace Kursello.Domain.Entities
{
    public class MasterPortfolio
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign key
        public int MasterId { get; set; }
        
        // Navigation property
        public Master Master { get; set; } = null!;
    }
}