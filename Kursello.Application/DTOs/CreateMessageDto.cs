namespace Kursello.Application.DTOs;

public class CreateMessageDto
{
    public string Content { get; set; } = string.Empty;
    public int ReceiverId { get; set; }
}