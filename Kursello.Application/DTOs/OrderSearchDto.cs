namespace Kursello.Application.DTOs;

public class OrderSearchDto
{
    public string? Title { get; set; }
    public string? Status { get; set; }
    public decimal? MaxBudget { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}