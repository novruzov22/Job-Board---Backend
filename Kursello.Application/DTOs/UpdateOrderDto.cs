namespace Kursello.Application.DTOs;

public class UpdateOrderDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal? Budget { get; set; }
    public string? Status { get; set; }
    public int? AcceptedMasterId { get; set; }
}