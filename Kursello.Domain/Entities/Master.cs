namespace Kursello.Domain.Entities
{
    public class Master : User
    {
        public string? Specialization { get; set; }
        public string? Description { get; set; }
        public decimal Rating { get; set; }
        public int CompletedOrders { get; set; }
        public int ExperienceYears { get; set; }
        
        // Navigation properties
        public ICollection<MasterPortfolio> Portfolio { get; set; } = new List<MasterPortfolio>();
        public ICollection<OrderResponse> OrderResponses { get; set; } = new List<OrderResponse>();
    }
}