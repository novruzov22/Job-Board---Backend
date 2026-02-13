using Microsoft.AspNetCore.Http;

namespace Kursello.Application.DTOs;

public class UpdatePortfolioItemDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
}
