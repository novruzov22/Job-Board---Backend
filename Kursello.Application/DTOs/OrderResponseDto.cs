namespace Kursello.Application.DTOs;

public class OrderResponseDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public int MasterId { get; set; }
    public string MasterName { get; set; } = string.Empty;
    public string MasterSpecialization { get; set; } = string.Empty;
    public string? MasterAvatarUrl { get; set; }
}