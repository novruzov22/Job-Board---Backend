namespace Kursello.Application.DTOs;

public class CreateUserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsMaster { get; set; }
    public string? Specialization { get; set; }
    public string? Description { get; set; }
    public int? ExperienceYears { get; set; }
}