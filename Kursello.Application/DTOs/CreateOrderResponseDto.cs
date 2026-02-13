namespace Kursello.Application.DTOs;

public class CreateOrderResponseDto
{
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
}
