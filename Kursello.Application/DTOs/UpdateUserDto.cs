namespace Kursello.Application.DTOs;

public class UpdateUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public string? Description { get; set; }
    public int? ExperienceYears { get; set; }
}