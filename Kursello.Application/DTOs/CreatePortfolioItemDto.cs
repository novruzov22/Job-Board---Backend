using Microsoft.AspNetCore.Http;

namespace Kursello.Application.DTOs;

public class CreatePortfolioItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IFormFile Image { get; set; } = null!;
}