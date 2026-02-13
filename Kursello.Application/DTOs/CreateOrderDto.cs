using Microsoft.AspNetCore.Http;

namespace Kursello.Application.DTOs;

public class CreateOrderDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Budget { get; set; }
    public IFormFile? Image { get; set; }
}
