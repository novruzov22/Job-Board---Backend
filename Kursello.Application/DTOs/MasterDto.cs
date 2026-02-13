namespace Kursello.Application.DTOs;

public class MasterDto : UserDto
{
    public string? Specialization { get; set; }
    public string? Description { get; set; }
    public decimal Rating { get; set; }
    public int CompletedOrders { get; set; }
    public int ExperienceYears { get; set; }
    public List<PortfolioItemDto> Portfolio { get; set; } = new();
}