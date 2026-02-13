using Microsoft.AspNetCore.Http;

namespace Kursello.Application.DTOs;

public class UpdateAvatarDto
{
    public IFormFile Avatar { get; set; } = null!;
}
