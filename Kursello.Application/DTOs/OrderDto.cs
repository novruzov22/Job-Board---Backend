namespace Kursello.Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Budget { get; set; }
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int? AcceptedMasterId { get; set; }
        public string? AcceptedMasterName { get; set; }
        public List<OrderResponseDto> Responses { get; set; } = new();
    }
}